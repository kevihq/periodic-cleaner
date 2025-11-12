using System;
using System.Windows;
using System.Windows.Forms;

namespace EphemeralFileManager.Views
{
    public class SystemTrayIcon : IDisposable
    {
        private readonly NotifyIcon _notifyIcon;

        public event EventHandler? OpenClicked;
        public event EventHandler? ExitClicked;

        public SystemTrayIcon()
        {
            _notifyIcon = new NotifyIcon();
            // An icon file is required. A placeholder will be used.
            // _notifyIcon.Icon = new System.Drawing.Icon("app.ico");
            _notifyIcon.Visible = true;

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Open", null, OnOpenClicked);
            contextMenu.Items.Add("Exit", null, OnExitClicked);
            _notifyIcon.ContextMenuStrip = contextMenu;
        }

        private void OnOpenClicked(object? sender, EventArgs e)
        {
            OpenClicked?.Invoke(this, EventArgs.Empty);
        }

        private void OnExitClicked(object? sender, EventArgs e)
        {
            ExitClicked?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            _notifyIcon.Dispose();
        }
    }
}
