using DataLayer.Database;
using DataLayer.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using UI.Command;

namespace UI.ViewModels
{
    public class LogList : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private ObservableCollection<DatabaseLog> _logs;
        public ObservableCollection<DatabaseLog> Logs
        {
            get => _logs;
            set
            {
                _logs = value;
                OnPropertyChanged(nameof(Logs));
            }
        }

        private DatabaseLog? _selectedLog;
        public DatabaseLog? SelectedLog
        {
            get => _selectedLog;
            set
            {
                _selectedLog = value;
                OnPropertyChanged(nameof(SelectedLog));
            }
        }

        public ICommand ShowDetailsCommand { get; }

        public LogList()
        {
            _logs = new ObservableCollection<DatabaseLog>();
            ShowDetailsCommand = new RelayCommand(ShowDetails, CanShowDetails);
            LoadLogs();
        }

        private void LoadLogs()
        {
            using var context = new DatabaseContext();
            var records = context.Logs.ToList();
            Logs = new ObservableCollection<DatabaseLog>(records);
        }

        private void ShowDetails(object? parameter)
        {
            if (SelectedLog == null) return;

            string message = $"Id:         {SelectedLog.Id}\n" +
                             $"Message:    {SelectedLog.Message}\n" +
                             $"Created At: {SelectedLog.Timestamp:yyyy-MM-dd HH:mm:ss}";

            MessageBox.Show(message, "Log Details", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool CanShowDetails(object? parameter) => SelectedLog != null;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

