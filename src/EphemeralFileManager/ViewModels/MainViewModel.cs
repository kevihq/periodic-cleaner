using EphemeralFileManager.Models;
using EphemeralFileManager.Services;
using EphemeralFileManager.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace EphemeralFileManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ConfigurationService _configService;
        private ObservableCollection<MonitoredFolder> _monitoredFolders = null!;
        private MonitoredFolder? _selectedFolder;

        public ObservableCollection<MonitoredFolder> MonitoredFolders
        {
            get { return _monitoredFolders; }
            set
            {
                _monitoredFolders = value;
                OnPropertyChanged(nameof(MonitoredFolders));
            }
        }

        public MonitoredFolder? SelectedFolder
        {
            get { return _selectedFolder; }
            set
            {
                _selectedFolder = value;
                OnPropertyChanged(nameof(SelectedFolder));
            }
        }

        public ICommand AddFolderCommand { get; }
        public ICommand EditFolderCommand { get; }
        public ICommand RemoveFolderCommand { get; }

        public MainViewModel()
        {
            _configService = new ConfigurationService();
            LoadConfiguration();

            AddFolderCommand = new RelayCommand(AddFolder);
            EditFolderCommand = new RelayCommand(EditFolder, CanEditFolder);
            RemoveFolderCommand = new RelayCommand(RemoveFolder, CanRemoveFolder);
        }

        private void LoadConfiguration()
        {
            var config = _configService.LoadConfiguration();
            MonitoredFolders = new ObservableCollection<MonitoredFolder>(config.MonitoredFolders);
        }

        public void SaveConfiguration()
        {
            var config = new Configuration { MonitoredFolders = new System.Collections.Generic.List<MonitoredFolder>(MonitoredFolders) };
            _configService.SaveConfiguration(config);
        }

        private void AddFolder(object? obj)
        {
            var dialog = new AddFolderDialog();
            if (dialog.ShowDialog() == true && dialog.Result != null)
            {
                MonitoredFolders.Add(dialog.Result);
                SaveConfiguration();
            }
        }

        private void EditFolder(object? obj)
        {
            if (SelectedFolder != null)
            {
                var dialog = new AddFolderDialog();
                dialog.Title = "Edit Monitored Folder";

                // Pre-populate with existing values
                dialog.FolderPathTextBox.Text = SelectedFolder.Path;
                dialog.AgeThresholdTextBox.Text = SelectedFolder.Rule.AgeThresholdDays.ToString();

                if (SelectedFolder.Rule.Action == CleanupAction.MoveToRecycleBin)
                {
                    dialog.RecycleBinRadio.IsChecked = true;
                }
                else if (SelectedFolder.Rule.Action == CleanupAction.MoveToArchive)
                {
                    dialog.ArchiveRadio.IsChecked = true;
                    dialog.ArchivePathTextBox.Text = SelectedFolder.Rule.ArchiveActionPath ?? "";
                }
                else
                {
                    dialog.DeletePermanentlyRadio.IsChecked = true;
                }

                if (dialog.ShowDialog() == true && dialog.Result != null)
                {
                    var index = MonitoredFolders.IndexOf(SelectedFolder);
                    if (index >= 0)
                    {
                        MonitoredFolders[index] = dialog.Result;
                        SaveConfiguration();
                    }
                }
            }
        }

        private bool CanEditFolder(object? obj)
        {
            return SelectedFolder != null;
        }

        private void RemoveFolder(object? obj)
        {
            if (SelectedFolder != null)
            {
                MonitoredFolders.Remove(SelectedFolder);
                SaveConfiguration();
            }
        }

        private bool CanRemoveFolder(object? obj)
        {
            return SelectedFolder != null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // A simple ICommand implementation
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute?.Invoke(parameter);
        }
    }
}
