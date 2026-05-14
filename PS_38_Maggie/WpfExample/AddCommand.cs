using DataLayer.Database;
using DataLayer.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Welcome.Others;

namespace WpfExample
{
    public class AddCommand : ICommand
    {
        public void Execute(object parameter)
        {
            var nameList = parameter as NamesList;
            if (nameList == null || string.IsNullOrWhiteSpace(nameList.FirstName)) return;

            var newName = string.Format("{0} {1}", nameList.FirstName, nameList.LastName);

            using (var db = new DatabaseContext())
            {
                var newUser = new DatabaseUser
                {
                    Name = newName,
                    Password = "123", 
                    Role = UserRolesEnum.STUDENT,
                    Expires = DateTime.Now.AddYears(1),
                    FacNumber = "000000000",
                    Email = "example@tu-sofia.bg"
                };

                db.Users.Add(newUser);
                db.Logs.Add(new DatabaseLog { Message = $"WPF: Added user {newName}" });
                db.SaveChanges();
            }

            nameList.Names.Add(newName);
            nameList.FirstName = nameList.LastName = "";
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public event EventHandler CanExecuteChanged;
    }
}
