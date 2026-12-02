using System;
using System.Drawing;
using System.Windows.Forms;

namespace NikonLiveControl;

public sealed class MainForm : Form
{
    private readonly Label timeLabel = new();
    private readonly Label statusLabel = new();
    private readonly NumericUpDown giftBonus = new() { Minimum = 0, Maximum = 600, Value = 2 };
    private readonly NumericUpDown likeBonus = new() { Minimum = 0, Maximum = 600, Value = 1 };
    private readonly NumericUpDown followBonus = new() { Minimum = 0, Maximum = 600, Value = 30 };
    private readonly NumericUpDown shareBonus = new() { Minimum = 0, Maximum = 600, Value = 15 };
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 1000 };
    private OverlayForm? overlay;
    private int seconds;
    private bool running;

    public MainForm()
    {
        Text = "NIKØN LIVE CONTROL";
        Width = 900; Height = 650;
        MinimumSize = new Size(780, 560);
        BackColor = Color.FromArgb(15, 16, 25);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        BuildUi();
        clock.Tick += (_, _) => { if (running) { seconds++; RefreshTimer(); } };
        clock.Start();
    }

    private void BuildUi()
    {
        var header = new Label { Text = "NIKØN LIVE CONTROL", Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 145, 255), AutoSize = true, Location = new Point(28, 22) };
        Controls.Add(header);
        var sub = new Label { Text = "LIVE TIMER  •  EVENT TESTER  •  TRANSPARENT OVERLAY",
            ForeColor = Color.Silver, AutoSize = true, Location = new Point(32, 67) };
        Controls.Add(sub);

        var timerBox = Group("STREAM TIMER", 28, 115, 400, 210);
        timeLabel.Text = "00:00:00"; timeLabel.Font = new Font("Consolas", 38, FontStyle.Bold);
        timeLabel.ForeColor = Color.White; timeLabel.AutoSize = true; timeLabel.Location = new Point(28, 38);
        timerBox.Controls.Add(timeLabel);
        AddButton(timerBox, "START", 28, 105, () => running = true);
        AddButton(timerBox, "PAUSE", 128, 105, () => running = false);
        AddButton(timerBox, "RESET", 228, 105, () => { running = false; seconds = 0; RefreshTimer(); });
        statusLabel.Text = "Bereit"; statusLabel.ForeColor = Color.LightGray;
        statusLabel.AutoSize = true; statusLabel.Location = new Point(30, 160); timerBox.Controls.Add(statusLabel);

        var eventBox = Group("EVENT-TESTER – ZEITBONI IN SEKUNDEN", 455, 115, 405, 390);
        AddEventRow(eventBox, "Geschenk", giftBonus, 48, () => Trigger("GESCHENK", (int)giftBonus.Value));
        AddEventRow(eventBox, "Like", likeBonus, 112, () => Trigger("LIKE", (int)likeBonus.Value));
        AddEventRow(eventBox, "Follower", followBonus, 176, () => Trigger("FOLLOW", (int)followBonus.Value));
        AddEventRow(eventBox, "Share", shareBonus, 240, () => Trigger("SHARE", (int)shareBonus.Value));
        AddButton(eventBox, "ALLE TESTS", 25, 310, () => {
            Trigger("GESCHENK", (int)giftBonus.Value);
            Trigger("LIKE", (int)likeBonus.Value);
            Trigger("FOLLOW", (int)followBonus.Value);
            Trigger("SHARE", (int)shareBonus.Value);
        }, 150);

        var overlayBox = Group("OVERLAY", 28, 350, 400, 155);
        var info = new Label { Text = "Transparentes Hochformat-Fenster: 1080 × 1920\nZum Einbinden in LIVE Studio die Fensteraufnahme verwenden.",
            AutoSize = true, ForeColor = Color.Gainsboro, Location = new Point(22, 35) };
        overlayBox.Controls.Add(info);
        AddButton(overlayBox, "OVERLAY ÖFFNEN", 22, 90, ShowOverlay, 190);
        AddButton(overlayBox, "OVERLAY SCHLIESSEN", 222, 90, () => { overlay?.Close(); overlay = null; }, 155);

        var footer = new Label { Text = "Hinweis: Diese Version enthaelt lokale Test-Events, noch keine echte TikTok-Verbindung.",
            AutoSize = true, ForeColor = Color.FromArgb(180, 180, 190), Location = new Point(30, 555) };
        Controls.Add(footer);
    }

    private Panel Group(string title, int x, int y, int w, int h)
    {
        var p = new Panel { Location = new Point(x, y), Size = new Size(w, h),
            BackColor = Color.FromArgb(28, 29, 43), BorderStyle = BorderStyle.FixedSingle };
        var t = new Label { Text = title, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 145, 255), Location = new Point(18, 12) };
        p.Controls.Add(t); Controls.Add(p); return p;
    }

    private void AddButton(Control parent, string text, int x, int y, Action action, int width = 90)
    {
        var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, 38),
            FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(105, 62, 170), ForeColor = Color.White,
            Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0;
        b.Click += (_, _) => action();
        parent.Controls.Add(b);
    }

    private void AddEventRow(Panel p, string name, NumericUpDown amount, int y, Action action)
    {
        var l = new Label { Text = name, AutoSize = true, ForeColor = Color.White, Location = new Point(22, y + 7) };
        amount.Location = new Point(140, y + 2); amount.Width = 75;
        AddButton(p, "TESTEN", 250, y - 2, action, 105);
        p.Controls.Add(l); p.Controls.Add(amount);
    }

    private void Trigger(string name, int bonus)
    {
        seconds = Math.Min(86400, seconds + bonus);
        statusLabel.Text = $"{name}: +{bonus} Sekunden";
        RefreshTimer();
        overlay?.ShowEvent(name, bonus);
    }

    private void RefreshTimer()
    {
        var t = TimeSpan.FromSeconds(seconds);
        timeLabel.Text = $"{(int)t.TotalHours:00}:{t.Minutes:00}:{t.Seconds:00}";
        overlay?.SetTimer(timeLabel.Text);
    }

    private void ShowOverlay()
    {
        if (overlay == null || overlay.IsDisposed)
        {
            overlay = new OverlayForm();
            overlay.SetTimer(timeLabel.Text);
            overlay.Show();
        }
        else overlay.Activate();
    }
}

public sealed class OverlayForm : Form
{
    private readonly Label timer = new();
    private readonly Label alert = new();
    private readonly System.Windows.Forms.Timer hide = new() { Interval = 3500 };

    public OverlayForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        Bounds = new Rectangle(100, 50, 360, 640); // Vorschau; Ausgabe im 9:16-Format
        BackColor = Color.Magenta;
        TransparencyKey = Color.Magenta;
        timer.ForeColor = Color.White;
        timer.BackColor = Color.Transparent;
        timer.Font = new Font("Consolas", 28, FontStyle.Bold);
        timer.AutoSize = true; timer.Location = new Point(25, 25);
        alert.ForeColor = Color.White;
        alert.BackColor = Color.FromArgb(35, 15, 25);
        alert.Font = new Font("Segoe UI", 19, FontStyle.Bold);
        alert.TextAlign = ContentAlignment.MiddleCenter;
        alert.Size = new Size(310, 110);
        alert.Location = new Point(25, 430);
        Controls.Add(timer); Controls.Add(alert);
        hide.Tick += (_, _) => { alert.Text = ""; hide.Stop(); };
    }

    public void SetTimer(string value) => timer.Text = value;

    public void ShowEvent(string name, int bonus)
    {
        alert.Text = $"★ {name} ★\n+{bonus} SEKUNDEN";
        hide.Stop(); hide.Start();
    }
}
