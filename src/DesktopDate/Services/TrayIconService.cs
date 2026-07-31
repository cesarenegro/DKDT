using System.Drawing;
using System.Windows.Forms;
using DesktopDate.Models;

namespace DesktopDate.Services;

public sealed class TrayIconService : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ToolStripMenuItem _editMenuItem;
    private readonly ToolStripMenuItem _lockMenuItem;
    private readonly ToolStripMenuItem _showHideMenuItem;
    private readonly ToolStripMenuItem _startupMenuItem;

    public TrayIconService(
        Action onEditPosition,
        Action onLockPosition,
        Action onSettings,
        Action onShowHide,
        Action<bool> onToggleStartup,
        Action onRestart,
        Action onAbout,
        Action onExit)
    {
        _editMenuItem = new ToolStripMenuItem("Edit position", null, (_, _) => onEditPosition());
        _lockMenuItem = new ToolStripMenuItem("Lock position", null, (_, _) => onLockPosition());
        _showHideMenuItem = new ToolStripMenuItem("Show / Hide", null, (_, _) => onShowHide());
        _startupMenuItem = new ToolStripMenuItem("Start with Windows");
        _startupMenuItem.CheckOnClick = true;
        _startupMenuItem.Click += (_, _) => onToggleStartup(_startupMenuItem.Checked);

        var menu = new ContextMenuStrip();
        menu.Items.Add("DesktopDate");
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_editMenuItem);
        menu.Items.Add(_lockMenuItem);
        menu.Items.Add("Settings", null, (_, _) => onSettings());
        menu.Items.Add(_showHideMenuItem);
        menu.Items.Add(_startupMenuItem);
        menu.Items.Add("Restart", null, (_, _) => onRestart());
        menu.Items.Add("About", null, (_, _) => onAbout());
        menu.Items.Add("Exit", null, (_, _) => onExit());

        _notifyIcon = new NotifyIcon
        {
            Text = "DesktopDate",
            Icon = LoadApplicationIcon(),
            Visible = true,
            ContextMenuStrip = menu,
        };

        _notifyIcon.DoubleClick += (_, _) => onSettings();
    }

    public void Update(AppSettings settings)
    {
        _editMenuItem.Enabled = settings.IsLocked;
        _lockMenuItem.Enabled = !settings.IsLocked;
        _showHideMenuItem.Text = settings.IsVisible ? "Hide" : "Show";
    }

    public void SetStartupChecked(bool isEnabled)
    {
        _startupMenuItem.Checked = isEnabled;
    }

    public void ShowNotification(string title, string message)
    {
        _notifyIcon.BalloonTipTitle = title;
        _notifyIcon.BalloonTipText = message;
        _notifyIcon.ShowBalloonTip(3000);
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }

    private static Icon LoadApplicationIcon()
    {
        try
        {
            var executablePath = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(executablePath))
            {
                return Icon.ExtractAssociatedIcon(executablePath) ?? SystemIcons.Application;
            }
        }
        catch
        {
        }

        return SystemIcons.Application;
    }
}
