using EphemeralFileManager.Models;
using System;
using System.Windows;
using System.Windows.Forms;

namespace EphemeralFileManager.Views
{
    public partial class AddFolderDialog : Window
    {
        public MonitoredFolder? Result { get; private set; }

        public AddFolderDialog()
        {
            InitializeComponent();
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            dialog.Description = "Select a folder to monitor";
            dialog.ShowNewFolderButton = false;

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                FolderPathTextBox.Text = dialog.SelectedPath;
            }
        }

        private void BrowseArchiveButton_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            dialog.Description = "Select archive folder";
            dialog.ShowNewFolderButton = true;

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ArchivePathTextBox.Text = dialog.SelectedPath;
            }
        }

        private void ArchiveRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (ArchivePathTextBox != null && BrowseArchiveButton != null)
            {
                ArchivePathTextBox.IsEnabled = true;
                BrowseArchiveButton.IsEnabled = true;
            }
        }

        private void ArchiveRadio_Unchecked(object sender, RoutedEventArgs e)
        {
            if (ArchivePathTextBox != null && BrowseArchiveButton != null)
            {
                ArchivePathTextBox.IsEnabled = false;
                BrowseArchiveButton.IsEnabled = false;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FolderPathTextBox.Text))
            {
                System.Windows.MessageBox.Show("Please select a folder to monitor.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(AgeThresholdTextBox.Text, out int days) || days <= 0)
            {
                System.Windows.MessageBox.Show("Please enter a valid number of days (greater than 0).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CleanupAction action;
            string? archivePath = null;

            if (RecycleBinRadio.IsChecked == true)
            {
                action = CleanupAction.MoveToRecycleBin;
            }
            else if (ArchiveRadio.IsChecked == true)
            {
                action = CleanupAction.MoveToArchive;
                archivePath = ArchivePathTextBox.Text;

                if (string.IsNullOrWhiteSpace(archivePath))
                {
                    System.Windows.MessageBox.Show("Please select an archive folder.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                action = CleanupAction.DeletePermanently;
            }

            Result = new MonitoredFolder
            {
                Path = FolderPathTextBox.Text,
                Rule = new CleanupRule
                {
                    AgeThresholdDays = days,
                    Action = action,
                    ArchiveActionPath = archivePath
                }
            };

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
