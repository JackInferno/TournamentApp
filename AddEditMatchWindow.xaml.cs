using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using TournamentApp.Models;
using TournamentApp.Repositories;

namespace TournamentApp.Views
{
    public partial class AddEditMatchWindow : Window
    {
        private int? matchId;
        private int currentTournamentId;

        private List<User> allUsers;

        private ICollectionView participant1View;
        private ICollectionView participant2View;
        private ICollectionView winnerView;

        public AddEditMatchWindow(int? matchId, int tournamentId)
        {
            InitializeComponent();

            this.matchId = matchId;
            this.currentTournamentId = tournamentId;

            LoadUsers();

            MatchDatePicker.SelectedDate = DateTime.Today;

            SetupFiltering();

            Participant1ComboBox.SelectionChanged += ParticipantComboBox_SelectionChanged;
            Participant2ComboBox.SelectionChanged += ParticipantComboBox_SelectionChanged;

            if (matchId.HasValue)
            {
                LoadMatchData(matchId.Value);
            }
            else
            {
                UpdateWinnerComboBox();
            }
        }
        private void ParticipantComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            UpdateWinnerComboBox();
        }

        private void UpdateWinnerComboBox()
        {
            var participant1 = Participant1ComboBox.SelectedItem as User;
            var participant2 = Participant2ComboBox.SelectedItem as User;

            var possibleWinners = new List<User>();

            if (participant1 != null)
                possibleWinners.Add(participant1);

            if (participant2 != null && (participant2.Id != participant1?.Id))
                possibleWinners.Add(participant2);

            WinnerComboBox.ItemsSource = possibleWinners;

            var winner = WinnerComboBox.SelectedItem as User;
            if (winner == null || !possibleWinners.Any(u => u.Id == winner.Id))
            {
                WinnerComboBox.SelectedItem = null;
            }
        }

        private void LoadUsers()
        {
            allUsers = UserRepository.GetAll();

            participant1View = CollectionViewSource.GetDefaultView(allUsers);
            Participant1ComboBox.ItemsSource = participant1View;

            participant2View = CollectionViewSource.GetDefaultView(allUsers);
            Participant2ComboBox.ItemsSource = participant2View;

            winnerView = CollectionViewSource.GetDefaultView(allUsers);
            WinnerComboBox.ItemsSource = winnerView;
        }

        private void SetupFiltering()
        {
            Participant1ComboBox.IsTextSearchEnabled = false;
            Participant1ComboBox.StaysOpenOnEdit = true;
            Participant1ComboBox.IsEditable = true;
            Participant1ComboBox.AddHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent,
                new System.Windows.Controls.TextChangedEventHandler((s, e) => {
                    var tb = s as System.Windows.Controls.TextBox;
                    if (tb != null)
                    {
                        participant1View.Filter = o => FilterUser(o, tb.Text);
                        participant1View.Refresh();
                    }
                }));

            Participant2ComboBox.IsTextSearchEnabled = false;
            Participant2ComboBox.StaysOpenOnEdit = true;
            Participant2ComboBox.IsEditable = true;
            Participant2ComboBox.AddHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent,
                new System.Windows.Controls.TextChangedEventHandler((s, e) => {
                    var tb = s as System.Windows.Controls.TextBox;
                    if (tb != null)
                    {
                        participant2View.Filter = o => FilterUser(o, tb.Text);
                        participant2View.Refresh();
                    }
                }));

            WinnerComboBox.IsTextSearchEnabled = false;
            WinnerComboBox.StaysOpenOnEdit = true;
            WinnerComboBox.IsEditable = true;
            WinnerComboBox.AddHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent,
                new System.Windows.Controls.TextChangedEventHandler((s, e) => {
                    var tb = s as System.Windows.Controls.TextBox;
                    if (tb != null)
                    {
                        winnerView.Filter = o => FilterUser(o, tb.Text);
                        winnerView.Refresh();
                    }
                }));
        }

        private bool FilterUser(object obj, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter)) return true;
            if (obj is User user)
            {
                return user.FullName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return false;
        }

        private void LoadMatchData(int id)
        {
            var match = MatchRepository.GetById(id);
            if (match == null)
            {
                MessageBox.Show("Матч не знайдено.");
                Close();
                return;
            }

            Participant1ComboBox.SelectedValue = match.Participant1Id;
            Participant2ComboBox.SelectedValue = match.Participant2Id;
            RoundTextBox.Text = match.Round;
            MatchDatePicker.SelectedDate = match.MatchDate;
            ScoreTextBox.Text = match.Score;
            WinnerComboBox.SelectedValue = match.WinnerId;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (Participant1ComboBox.SelectedValue == null || Participant2ComboBox.SelectedValue == null)
            {
                MessageBox.Show("Оберіть обох учасників.");
                return;
            }

            int participant1Id = (int)Participant1ComboBox.SelectedValue;
            int participant2Id = (int)Participant2ComboBox.SelectedValue;

            if (!int.TryParse(Points1TextBox.Text.Trim(), out int points1))
            {
                MessageBox.Show("Некоректне значення балів для учасника 1.");
                return;
            }
            if (!int.TryParse(Points2TextBox.Text.Trim(), out int points2))
            {
                MessageBox.Show("Некоректне значення балів для учасника 2.");
                return;
            }

            if (participant1Id == participant2Id)
            {
                MessageBox.Show("Учасники повинні бути різними.");
                return;
            }

            int? winnerId = (int?)WinnerComboBox.SelectedValue;

            if (winnerId != null && winnerId != participant1Id && winnerId != participant2Id)
            {
                MessageBox.Show("Переможець повинен бути одним із учасників матчу.");
                return;
            }

            var match = new Match
            {
                Id = matchId ?? 0,
                TournamentId = currentTournamentId,
                Participant1Id = participant1Id,
                Participant2Id = participant2Id,
                Round = RoundTextBox.Text.Trim(),
                MatchDate = MatchDatePicker.SelectedDate,
                Score = string.IsNullOrWhiteSpace(ScoreTextBox.Text) ? null : ScoreTextBox.Text.Trim(),
                WinnerId = winnerId
            };

            try
            {
                if (matchId.HasValue)
                {
                    MatchRepository.UpdateMatch(match);
                    ResultRepository.AddOrUpdatePoints(currentTournamentId, participant1Id, points1);
                    ResultRepository.AddOrUpdatePoints(currentTournamentId, participant2Id, points2);
                    UserRepository.AddToUserRating(participant1Id, points1);
                    UserRepository.AddToUserRating(participant2Id, points2);
                }
                else
                {
                    MatchRepository.InsertMatch(match);
                    ResultRepository.AddOrUpdatePoints(currentTournamentId, participant1Id, points1);
                    ResultRepository.AddOrUpdatePoints(currentTournamentId, participant2Id, points2);
                    UserRepository.AddToUserRating(participant1Id, points1);
                    UserRepository.AddToUserRating(participant2Id, points2);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні матчу: " + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
