using System.Windows;
using System.Diagnostics;
using TournamentApp.Views;
using Microsoft.VisualBasic;

namespace TournamentApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Debug.WriteLine("InitializeComponent");
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new TournamentWindow(UserRole.Guest);
            window.Show();
            this.Close();
        }

        private void OrganizerButton_Click(object sender, RoutedEventArgs e)
        {
            string password = Interaction.InputBox("Введіть пароль для входу як організатор:", "Авторизація", "", -1, -1);

            if (password == "admin123")
            {
                var window = new TournamentWindow(UserRole.Organizer);
                window.Show();
                this.Close();
            }
            else if (!string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Неправильний пароль", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
