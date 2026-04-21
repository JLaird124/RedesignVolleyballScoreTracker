using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Text.Json;
using VolleyballGameManager.src.model;
using VolleyballGameManager.src.services;

namespace VolleyballGameManager.src.viewmodel
{
    public partial class RotationViewModel : ObservableObject
    {
        private readonly MatchState _state;
        public MatchState State => _state;

        private static readonly int[] EnemyPresetPool =
            { 80, 15, 10, 12, 97, 39, 6, 5, 7, 3, 53, 2, 11, 22, 33, 44, 55, 66 };

        public RotationViewModel(MatchState state) => _state = state;

        public void InitFromSelectedPlayersJson(string json)
        {
            var selected = JsonSerializer.Deserialize<List<PlayerItem>>(json) ?? new();
            var ordered = selected.OrderBy(p => p.PlayerNumber).ToList();

            _state.Team.Clear();
            _state.Subs.Clear();
            _state.Enemy.Clear();

            foreach (var p in ordered.Take(6)) _state.Team.Add(p);
            foreach (var p in ordered.Skip(6).Take(2)) _state.Subs.Add(p);

            var rng = new Random();
            var used = new HashSet<int>();
            while (_state.Enemy.Count < 6)
            {
                var num = EnemyPresetPool[rng.Next(EnemyPresetPool.Length)];
                if (used.Add(num))
                    _state.Enemy.Add(new PlayerItem { PlayerNumber = num, FirstName = "Enemy" });
            }

            _state.TeamScore = 0;
            _state.EnemyScore = 0;
            _state.LastRallyWon = false;

            _state.Render();
            _state.ResetMatchCounters();
            _state.IsHomeServing = false;

            _state.SaveSetStartSnapshot();
        }

        private void Rotate(ObservableCollection<PlayerItem> six)
        {
            if (six.Count < 6) return;

            var temp = six[0];
            six[0] = six[1];
            six[1] = six[2];
            six[2] = six[3];
            six[3] = six[4];
            six[4] = six[5];
            six[5] = temp;

            _state.Render();
        }

        private bool ShouldEndSet()
        {
            if (_state.TeamScore >= 25 || _state.EnemyScore >= 25)
                return Math.Abs(_state.TeamScore - _state.EnemyScore) >= 2;

            return false;
        }

        [RelayCommand]
        private async Task OpenSubs()
            => await Shell.Current.GoToAsync("subs");

        [RelayCommand]
        private async Task Timeout()
        {
            _ = _state.TryStartTimeout(out _);
        }

        [RelayCommand]
        public void WinPoint()
        {
            if (_state.IsTimeoutActive) return;

            if (!_state.IsHomeServing)
            {
                Rotate(_state.Team);
                _state.IsHomeServing = true;
            }

            _state.TeamScore++;

            if (ShouldEndSet())
                _state.ResetForNewSet();
        }

        [RelayCommand]
        public void LosePoint()
        {
            if (_state.IsTimeoutActive) return;

            if (_state.IsHomeServing)
            {
                Rotate(_state.Enemy);
                _state.IsHomeServing = false;
            }

            _state.EnemyScore++;

            if (ShouldEndSet())
                _state.ResetForNewSet();
        }
    }
}
