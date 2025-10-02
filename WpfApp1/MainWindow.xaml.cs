using System.Text;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using WpfApp1;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows;
using System.ComponentModel;
using WpfApp1;

namespace WpfApp1
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly UsersContext _db = new UsersContext();

        public event System.Action UserCreated;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private int _id;
        public int ID
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        private string _firstName = "";
        public string firstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(firstName)); }
        }

        private string _lastName = "";
        public string lastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(lastName)); }
        }

        private string _email = "";
        public string email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(email)); }
        }

        private int? _age;
        public int? age
        {
            get => _age;
            set { _age = value; OnPropertyChanged(nameof(age)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var existingUser = _db.UsersTables.FirstOrDefault(u => u.Id == ID);
                if (existingUser != null)
                {
                    MessageBox.Show($"Пользователь с ID = {ID} уже существует!");
                    return;
                }

                var user = new UsersTable
                {
                    Id = ID,
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    Age = age
                };

                _db.UsersTables.Add(user);
                _db.SaveChanges();

                MessageBox.Show($"Данные сохранены!\nID: {ID}\nИмя: {firstName}\nФамилия: {lastName}\nEmail: {email}\nВозраст: {age}");

                UserCreated?.Invoke();

                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
