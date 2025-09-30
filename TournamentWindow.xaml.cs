using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Collections.Generic;
using TournamentApp.Models;
using TournamentApp.Repositories;
using TournamentApp.ViewModels;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Data;

namespace TournamentApp.Views
{
    public partial class TournamentWindow : Window
    {
        private readonly DispatcherTimer _matchUpdateTimer = new DispatcherTimer();
        private Tournament? _selectedTournament;
        public UserRole CurrentUserRole { get; private set; }

        public TournamentWindow(UserRole userRole)
        {
            InitializeComponent();

            CurrentUserRole = userRole;

            LoadTournaments();

            _matchUpdateTimer.Interval = TimeSpan.FromSeconds(5);
            _matchUpdateTimer.Tick += (s, e) =>
            {
                RefreshMatches();
                RefreshOnlineResults();
            };
            _matchUpdateTimer.Start();
        }

        #region Tournament Methods

        private void LoadTournaments()
        {
            TournamentRepository.UpdateTournamentStatuses();

            var tournaments = TournamentRepository.GetAllSorted();
            TournamentsGrid.ItemsSource = tournaments;

            var cities = new List<string> { "Київ", "Львів", "Харків", "Одеса", "Дніпро", "Черкаси" };
            CityComboBox.ItemsSource = cities;

            if (tournaments.Any())
            {
                TournamentsGrid.SelectedItem = tournaments.First();
            }
            else
            {
                ClearTournamentSelection();
            }
        }

        private void ClearTournamentSelection()
        {
            _selectedTournament = null;
            MatchesGrid.ItemsSource = null;
            BracketView.ItemsSource = null;
            SelectedTournamentTitle.Text = "Оберіть турнір зі списку нижче";
            SelectedTournamentTitle.Visibility = Visibility.Visible;
        }

        private void ApplyTournamentFilters()
        {
            if (StartDatePicker == null || EndDatePicker == null || CityComboBox == null || StatusComboBox == null)
                return;

            var start = StartDatePicker.SelectedDate;
            var end = EndDatePicker.SelectedDate;
            var city = CityComboBox.SelectedItem as string;
            var status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString();

            var tournaments = TournamentRepository.GetFiltered(start, end, city, status);
            TournamentsGrid.ItemsSource = tournaments;

            TournamentsGrid.SelectedItem = tournaments.FirstOrDefault();

            if (!tournaments.Any())
                ClearTournamentSelection();
        }

        private void ResetTournamentFilters()
        {
            StartDatePicker.SelectedDate = null;
            EndDatePicker.SelectedDate = null;
            CityComboBox.SelectedItem = null;
            StatusComboBox.SelectedIndex = 0;

            LoadTournaments();
        }

        #endregion

        #region Matches and Bracket Methods

        private void RefreshMatches()
        {
            if (_selectedTournament != null)
            {
                MatchesGrid.ItemsSource = MatchRepository.GetByTournament(_selectedTournament.Id);
            }
            else
            {
                MatchesGrid.ItemsSource = MatchRepository.GetAll();
            }
        }

        private void RefreshOnlineResults()
        {
            if (_selectedTournament != null)
            {
                var matches = MatchRepository.GetByTournament(_selectedTournament.Id)
                    .Where(m => m.Status != "Заплановано")
                    .ToList();

                if (matches.Count == 0)
                {
                    MatchesGrid.ItemsSource = null;
                    MatchesGrid.Visibility = Visibility.Collapsed;
                    NoMatchesTextBlock.Visibility = Visibility.Visible;
                }
                else
                {
                    MatchesGrid.ItemsSource = matches;
                    MatchesGrid.Visibility = Visibility.Visible;
                    NoMatchesTextBlock.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                MatchesGrid.ItemsSource = null;
                MatchesGrid.Visibility = Visibility.Collapsed;
                NoMatchesTextBlock.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadBracket(int tournamentId)
        {
            var allMatches = MatchRepository.GetByTournament(tournamentId);

            var grouped = allMatches
                .Where(m => !string.IsNullOrEmpty(m.Round))
                .GroupBy(m => m.Round)
                .Select(g => new RoundGroup
                {
                    Round = g.Key,
                    Matches = g.ToList()
                })
                .OrderBy(g => g.Round)
                .ToList();

            BracketView.ItemsSource = grouped;
        }

        #endregion

        #region Player Ratings Methods

        private void LoadPlayerRatings()
        {
            var allUsers = UserRepository.GetAll();

            int? tournamentId = _selectedTournament?.Id;
            List<Result> allResults = tournamentId.HasValue
                ? ResultRepository.GetByTournament(tournamentId.Value)
                : new List<Result>();

            var playerRatings = allUsers.Select(user =>
            {
                var tournamentPoints = tournamentId.HasValue
                    ? allResults
                        .Where(r => r.ParticipantId == user.Id && r.TournamentId == tournamentId.Value)
                        .Sum(r => r.Points ?? 0)
                    : 0;

                return new PlayerRatingViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    OverallRating = user.Rating,
                    TournamentRating = tournamentPoints
                };
            }).ToList();

            var collectionView = CollectionViewSource.GetDefaultView(playerRatings);
            collectionView.Filter = PlayerFilter;
            PlayersGrid.ItemsSource = collectionView;
        }

        private bool PlayerFilter(object item)
        {
            if (string.IsNullOrWhiteSpace(PlayerSearchBox.Text))
                return true;

            var player = item as PlayerRatingViewModel;
            return player.FullName.IndexOf(PlayerSearchBox.Text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        #endregion

        #region Event Handlers

        private void TournamentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TournamentsGrid.SelectedItem is Tournament selectedTournament)
            {
                _selectedTournament = selectedTournament;
                SelectedTournamentTitle.Text = $"Обраний турнір: {selectedTournament.Name}";
                SelectedTournamentTitle.Visibility = Visibility.Visible;

                RefreshAllDataForSelectedTournament();
            }
            else
            {
                ClearTournamentSelection();
            }
        }

        private void RefreshAllDataForSelectedTournament()
        {
            if (_selectedTournament == null)
                return;

            RefreshMatches();
            RefreshOnlineResults();
            LoadBracket(_selectedTournament.Id);
            LoadPlayerRatings();
        }

        private void TournamentsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var dataGrid = (DataGrid)sender;
            DependencyObject source = (DependencyObject)e.OriginalSource;

            while (source != null && source is not DataGridRow)
            {
                source = VisualTreeHelper.GetParent(source);
            }

            if (source is DataGridRow row && row.Item is Tournament selectedTournament)
            {
                TournamentsGrid.SelectedItem = selectedTournament;

                Dispatcher.BeginInvoke(new Action(() =>
                {
                    MainTabControl.SelectedIndex = 1;
                }), DispatcherPriority.Background);
            }
        }

        private void FilterTournamentsButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyTournamentFilters();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            ApplyTournamentFilters();
        }

        private void ResetFiltersTournamentButton_Click(object sender, RoutedEventArgs e)
        {
            ResetTournamentFilters();
        }

        private void PlayerSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CollectionViewSource.GetDefaultView(PlayersGrid.ItemsSource)?.Refresh();
        }

        #endregion
        private void CreateTournamentButton_Click(object sender, RoutedEventArgs e)
        {
            var createWindow = new CreateTournamentWindow();
            var result = createWindow.ShowDialog();

            if (result == true)
            {
                TournamentsGrid.ItemsSource = TournamentRepository.GetAllSorted();
            }
        }
        private void AddMatchButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTournament == null)
                return;

            var addMatchWindow = new AddEditMatchWindow(null, _selectedTournament.Id);
            if (addMatchWindow.ShowDialog() == true)
            {
                RefreshAllDataForSelectedTournament();
            }
        }

        private void EditMatchButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTournament == null)
                return;

            if (sender is Button btn && btn.Tag is int matchId)
            {
                var addEditMatchWindow = new AddEditMatchWindow(matchId, _selectedTournament.Id);
                if (addEditMatchWindow.ShowDialog() == true)
                {
                    RefreshAllDataForSelectedTournament();
                }
            }
        }
        private void AddPlayerButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddPlayerWindow();
            if (addWindow.ShowDialog() == true)
            {
                var updated = UserRepository.GetAll();
                PlayersGrid.ItemsSource = updated;
            }
        }
    }
}
