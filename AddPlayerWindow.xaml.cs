using System;
using System.Windows;
using TournamentApp.Models;
using TournamentApp.Repositories;

namespace TournamentApp.Views
{
    public partial class AddPlayerWindow : Window
    {
        public AddPlayerWindow()
        {
            InitializeComponent();
            BirthDatePicker.SelectedDate = DateTime.Today.AddYears(-18);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(GenderTextBox.Text) ||
                BirthDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заповніть усі поля.");
                return;
            }

            var genderChar = GenderTextBox.Text.Trim().ToUpper();
            if (genderChar != "M" && genderChar != "F")
            {
                MessageBox.Show("Стать повинна бути 'M' або 'F'.");
                return;
            }

            var newUser = new User
            {
                FullName = FullNameTextBox.Text.Trim(),
                BirthDate = BirthDatePicker.SelectedDate.Value,
                Gender = genderChar[0],
                Rating = 0
            };

            try
            {
                UserRepository.InsertUser(newUser);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка додавання гравця: " + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
