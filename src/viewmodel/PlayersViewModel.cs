using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using VolleyballGameManager.src.model;
using VolleyballGameManager.src.services;

namespace VolleyballGameManager.src.viewmodel
{
    public partial class PlayersViewModel : ObservableObject
    {
        protected readonly DbService _db;

        public ObservableCollection<PlayerItem> Players { get; } = new();

        [ObservableProperty] private int coachId;
        [ObservableProperty] private string errorMessage = "";
        [ObservableProperty] private bool isBusy;

        public int SelectedCount => Players.Count(p => p.IsSelected);

        public PlayersViewModel(DbService db) => _db = db;

        [RelayCommand]
        public async Task LoadPlayers(int coachId)
        {
            try
            {
                IsBusy = true;
                ErrorMessage = "";
                Players.Clear();

                var list = await _db.GetPlayersAsync(coachId);
                foreach (var p in list)
                    Players.Add(p);

                HookSelection();
                OnPropertyChanged(nameof(SelectedCount));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load players: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task AddPlayer()
        {
            await Shell.Current.GoToAsync($"addplayer?coachId={CoachId}");
        }

        [RelayCommand]
        private async Task StartMatch()
        {
            var selected = Players
                .Where(p => p.IsSelected)
                .OrderBy(p => p.PlayerNumber)
                .ToList();

            if (selected.Count != 8)
            {
                ErrorMessage = "Please select exactly 8 players.";
                return;
            }

            var json = JsonSerializer.Serialize(selected);
            var encoded = Uri.EscapeDataString(json);

            await Shell.Current.GoToAsync($"rotation?coachId={CoachId}&players={encoded}");
        }

        private void HookSelection()
        {
            foreach (var p in Players)
            {
                p.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(PlayerItem.IsSelected))
                    {
                        if (Players.Count(x => x.IsSelected) > 8)
                        {
                            p.IsSelected = false;
                            ErrorMessage = "You can only select 8 players.";
                        }
                        else
                        {
                            ErrorMessage = "";
                        }

                        OnPropertyChanged(nameof(SelectedCount));
                    }
                };
            }
        }
    }
}
