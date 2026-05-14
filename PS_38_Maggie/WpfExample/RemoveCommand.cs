using System;
using System.Linq;
using System.Windows.Input;
using DataLayer.Database;
using DataLayer.Model;

namespace WpfExample
{
    public class RemoveCommand : ICommand
    {
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            var nameList = parameter as NamesList;
            return nameList != null && !string.IsNullOrEmpty(nameList.SelectedName);
        }

        public void Execute(object parameter)
        {
            var nameList = parameter as NamesList;
            var nameToDelete = nameList?.SelectedName;

            if (string.IsNullOrEmpty(nameToDelete)) return;

            try
            {
                using (var db = new DatabaseContext())
                {
                    var user = db.Users.FirstOrDefault(u => u.Name == nameToDelete);
                    if (user != null)
                    {
                        db.Users.Remove(user);

                        db.Logs.Add(new DatabaseLog { Message = $"WPF: Deleted user {nameToDelete}" });

                        db.SaveChanges();
                    }
                }

                nameList.Names.Remove(nameToDelete);

                nameList.SelectedName = null;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Грешка при триене от базата: " + ex.Message);
            }
        }
    }
}