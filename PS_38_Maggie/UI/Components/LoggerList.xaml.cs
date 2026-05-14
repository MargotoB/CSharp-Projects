using DataLayer.Database;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using System.Windows.Input;
using DataLayer.Model; 

namespace UI.Components
{
    public partial class LoggerList : UserControl
    {
        public LoggerList()
        {
            InitializeComponent();
            
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }

            LoadLogs();
        }

        private void LoadLogs()
        {
            using (var context = new DatabaseContext())
            {
                // Ensure the database exists and fetch logs
                context.Database.EnsureCreated();
                var logs = context.Logs.ToList();
                logGrid.DataContext = logs;
            }
        }

        private void logGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Cast the selected item to your log model
            if (logGrid.SelectedItem is DatabaseLog selectedLog)
            {
                // Format the message details
                string details = $"--- Log Event Details ---\n\n" +
                                 $"Timestamp: {selectedLog.Timestamp}\n" +
                                 $"Message: {selectedLog.Message}";

                // Display the formatted message
                MessageBox.Show(details, "Log Entry Details", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}