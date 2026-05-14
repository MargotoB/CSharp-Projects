using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using DataLayer.Database;
using DataLayer.Model;
using WpfExample;

public class NamesList : INotifyPropertyChanged
{
    string _firstName = "";
    string _lastName = "";
    string _selectedName;

    public NamesList()
    {
        Names = new ObservableCollection<string>();
        LoadDataFromDb();
    }

    private void LoadDataFromDb()
    {
        using (var db = new DatabaseContext())
        {
            db.Database.EnsureCreated();

            var users = db.Users.Select(u => u.Name).ToList();
            foreach (var name in users)
            {
                Names.Add(name);
            }
        }
    }

    public string FirstName
    {
        get { return _firstName; }
        set
        {
            if (_firstName != value)
            {
                _firstName = value;
                OnPropertyChanged("FirstName");
            }
        }
    }

    public string LastName
    {
        get { return _lastName; }
        set
        {
            if (_lastName != value)
            {
                _lastName = value;
                OnPropertyChanged("LastName");
            }
        }
    }

    public string SelectedName
    {
        get { return _selectedName; }
        set
        {
            if (_selectedName != value)
            {
                _selectedName = value;
                OnPropertyChanged("SelectedName");
            }
        }
    }

    public ObservableCollection<string> Names { get; private set; }

    private void OnPropertyChanged(string property)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(property));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public AddCommand AddNameCommand => new AddCommand();
    public RemoveCommand RemoveNameCommand => new RemoveCommand();
    public InfoCommand InformationCommand => new InfoCommand();
}