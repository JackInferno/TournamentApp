using System;
using System.Windows;
using TournamentApp.Models;
using TournamentApp.Repositories;

namespace TournamentApp.Views
{
    public partial class CreateTournamentWindow : Window
    {
        public CreateTournamentWindow()
        {
            InitializeComponent();
            StartDatePicker.SelectedDate = DateTime.Today;
            EndDatePicker.SelectedDate = DateTime.Today;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTournament.Text))
            {
                MessageBox.Show("Вкажіть назву турніру");
                return;
            }

            var tournament = new Tournament
            {
                Name = NameTournament.Text.Trim(),
                Location = string.IsNullOrWhiteSpace(LocationTournament.Text) ? null : LocationTournament.Text.Trim(),
                StartDate = StartDatePicker.SelectedDate,
                EndDate = EndDatePicker.SelectedDate,
                Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim(),
                Organizer = string.IsNullOrWhiteSpace(OrganizerTournament.Text) ? null : OrganizerTournament.Text.Trim(),
                Status = "planned"
            };

            try
            {
                TournamentRepository.InsertTournament(tournament);
                MessageBox.Show("Турнір створено");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при створенні турніру: " + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
