using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VolleyballGameManager.src.services;

namespace VolleyballGameManager.src.viewmodel
{
    public partial class SubsViewModel : ObservableObject
    {
        private readonly MatchState _state;
        public MatchState State => _state;

        [ObservableProperty] private int selectedSubIndex = -1;
        [ObservableProperty] private int selectedTeamIndex = -1;
        [ObservableProperty] private string errorMessage = "";

        public SubsViewModel(MatchState state) => _state = state;

        [RelayCommand]
        private void SelectSub(object param)
        {
            if (!int.TryParse(param?.ToString(), out var index))
                return;

            SelectedSubIndex = index;
            ErrorMessage = "";
        }

        [RelayCommand]
        private void SelectTeam(object param)
        {
            if (!int.TryParse(param?.ToString(), out var index))
                return;

            SelectedTeamIndex = index;
            ErrorMessage = "";
        }

        private int GetTappedCourtNumber()
        {
            string s = SelectedTeamIndex switch
            {
                0 => State.P1,
                1 => State.P2,
                2 => State.P3,
                3 => State.P4,
                4 => State.P5,
                5 => State.P6,
                _ => ""
            };

            return int.TryParse(s, out var n) ? n : -1;
        }

        [RelayCommand]
        private async Task Confirm()
        {
            ErrorMessage = "";

            if (State.SubstitutionsUsed >= 3)
            {
                ErrorMessage = "No substitutions left (max 3 per game).";
                return;
            }

            if (SelectedSubIndex < 0)
            {
                ErrorMessage = "Tap a sub first.";
                return;
            }

            if (SelectedTeamIndex < 0)
            {
                ErrorMessage = "Tap a court player to swap with.";
                return;
            }

            var courtNumber = GetTappedCourtNumber();
            if (courtNumber < 0)
            {
                ErrorMessage = "Invalid court player selection.";
                return;
            }

            if (!State.TrySwapSubWithTeamByNumber(SelectedSubIndex, courtNumber, out var err))
            {
                ErrorMessage = err;
                return;
            }

            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task Cancel() => await Shell.Current.GoToAsync("..");
    }
}
