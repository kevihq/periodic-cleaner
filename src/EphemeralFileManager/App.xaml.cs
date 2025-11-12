using EphemeralFileManager.Services;
using EphemeralFileManager.Views;
using System;
using System.Threading;
using System.Windows;

namespace EphemeralFileManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private System.Threading.Timer? _cleanupTimer;
        private ConfigurationService? _configService;
        private FileCleanupService? _cleanupService;
        private SystemTrayIcon? _trayIcon;
        private MainWindow? _mainWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _configService = new ConfigurationService();
            _cleanupService = new FileCleanupService();
            _trayIcon = new SystemTrayIcon();
            _trayIcon.OpenClicked += OnOpenClicked;
            _trayIcon.ExitClicked += OnExitClicked;

            _mainWindow = new MainWindow();

            // Run the cleanup service every 24 hours
            _cleanupTimer = new System.Threading.Timer(Cleanup, null, TimeSpan.Zero, TimeSpan.FromHours(24));
        }

        private void OnOpenClicked(object? sender, EventArgs e)
        {
            _mainWindow?.Show();
        }

        private void OnExitClicked(object? sender, EventArgs e)
        {
            Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _trayIcon?.Dispose();
            base.OnExit(e);
        }

        private void Cleanup(object? state)
        {
            var config = _configService?.LoadConfiguration();
            if (config != null)
            {
                _cleanupService?.Cleanup(config);
            }
        }
    }
}
