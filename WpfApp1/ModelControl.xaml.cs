using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для ModelControl.xaml
    /// </summary>using System.Collections.ObjectModel;
    public partial class UsersView : UserControl, INotifyPropertyChanged
    {
        private readonly UsersContext _db = new UsersContext();
        private ObservableCollection<UsersTable> _users;

        public ObservableCollection<UsersTable> Users
        { 
            get => _users;
            set
            {
                _users = value;
                OnPropertyChanged(nameof(Users));
            }
        }

        public UsersView()
        {
            InitializeComponent();
            DataContext = this;
            LoadUsers();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void LoadUsers()
        {
            Users = new ObservableCollection<UsersTable>(_db.UsersTables.ToList());
        }
        private void deleteCell(int Id)
        {
           var UserDelete = _db.UsersTables.FirstOrDefault(x => x.Id == Id);

            try
            {
                _db.UsersTables.Remove(UserDelete);
                _db.SaveChanges();
            }
            catch (Exception ex) { Console.WriteLine(ex); }
                
        }
        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            var createUserWindow = new MainWindow();
            createUserWindow.UserCreated += OnUserCreated;
            createUserWindow.Show();
        }

        private int _delId = 0;
        public int delId
        {
            get => _delId;
            set { _delId = value; OnPropertyChanged(nameof(delId)); }
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            deleteCell(delId);
            LoadUsers();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }
        private void OnUserCreated()
        {
            LoadUsers();
        }
    }
}