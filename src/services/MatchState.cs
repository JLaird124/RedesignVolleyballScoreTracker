using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using VolleyballGameManager.src.model;

namespace VolleyballGameManager.src.services
{
    public partial class MatchState : ObservableObject
    {
        #region Vars
        public Guid InstanceId { get; } = Guid.NewGuid();

        public ObservableCollection<PlayerItem> Team { get; } = new();  
        public ObservableCollection<PlayerItem> Enemy { get; } = new();  
        public ObservableCollection<PlayerItem> Subs { get; } = new();

        [ObservableProperty] private int teamScore;
        [ObservableProperty] private int enemyScore; 
        [ObservableProperty] private string p1 = "";
        [ObservableProperty] private string p2 = "";
        [ObservableProperty] private string p3 = "";
        [ObservableProperty] private string p4 = "";
        [ObservableProperty] private string p5 = "";
        [ObservableProperty] private string p6 = "";

        [ObservableProperty] private string e1 = "";
        [ObservableProperty] private string e2 = "";
        [ObservableProperty] private string e3 = "";
        [ObservableProperty] private string e4 = "";
        [ObservableProperty] private string e5 = "";
        [ObservableProperty] private string e6 = "";

        [ObservableProperty] private bool isTimeoutActive;
        [ObservableProperty] private int timeoutSecondsRemaining;
        [ObservableProperty] private int timeoutsUsed;
        [ObservableProperty] private int substitutionsUsed;

        [ObservableProperty] private bool isHomeServing;

        public int SubstitutionsLeft => Math.Max(0, 3 - SubstitutionsUsed);
        public int TimeoutsLeft => Math.Max(0, 2 - TimeoutsUsed);

        public bool CanTimeout => !IsTimeoutActive && TimeoutsLeft > 0;
        public bool CanSub => SubstitutionsLeft > 0;
        public bool LastRallyWon { get; set; } = false;
        public bool TimeoutUsed1 => TimeoutsLeft <= 1;
        public bool TimeoutUsed2 => TimeoutsLeft <= 0;
        public bool SubUsed1 => SubstitutionsUsed >= 1;
        public bool SubUsed2 => SubstitutionsUsed >= 2;
        public bool SubUsed3 => SubstitutionsUsed >= 3;
        public bool ShowHomeServeBall => IsHomeServing;
        public bool ShowAwayServeBall => !IsHomeServing;

        private List<PlayerItem> _startTeam = new();
        private List<PlayerItem> _startEnemy = new();
        private List<PlayerItem> _startSubs = new();

        private System.Timers.Timer? _timeoutTimer;
        #endregion

        partial void OnTimeoutsUsedChanged(int value)
        {
            OnPropertyChanged(nameof(TimeoutsLeft));
            OnPropertyChanged(nameof(TimeoutUsed1));
            OnPropertyChanged(nameof(TimeoutUsed2));
            OnPropertyChanged(nameof(CanTimeout));
        }

        partial void OnIsTimeoutActiveChanged(bool value)
        {
            OnPropertyChanged(nameof(CanTimeout));
        }

        partial void OnSubstitutionsUsedChanged(int value)
        {
            OnPropertyChanged(nameof(SubstitutionsLeft));
            OnPropertyChanged(nameof(SubUsed1));
            OnPropertyChanged(nameof(SubUsed2));
            OnPropertyChanged(nameof(SubUsed3));
            OnPropertyChanged(nameof(CanSub));
        }

        public void ResetMatchCounters()
        {
            SubstitutionsUsed = 0;
            TimeoutsUsed = 0;

            IsTimeoutActive = false;
            TimeoutSecondsRemaining = 0;

            _timeoutTimer?.Stop();
            _timeoutTimer?.Dispose();
            _timeoutTimer = null;
        }

        public bool TryStartTimeout(out string error)
        {
            error = "";

            if (IsTimeoutActive)
            {
                error = "Timeout already running.";
                return false;
            }

            if (TimeoutsUsed >= 2)
            {
                error = "No timeouts left (max 2 per game).";
                return false;
            }

            TimeoutsUsed++;

            TimeoutSecondsRemaining = 60;
            IsTimeoutActive = true;

            _timeoutTimer?.Stop();
            _timeoutTimer?.Dispose();

            _timeoutTimer = new System.Timers.Timer(1000);
            _timeoutTimer.Elapsed += (_, __) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TimeoutSecondsRemaining--;

                    if (TimeoutSecondsRemaining <= 0)
                    {
                        TimeoutSecondsRemaining = 0;
                        IsTimeoutActive = false;

                        _timeoutTimer?.Stop();
                        _timeoutTimer?.Dispose();
                        _timeoutTimer = null;
                    }
                });
            };

            _timeoutTimer.Start();
            return true;
        }

        public void Render()
        {
            P1 = Team.Count > 0 ? Team[0].PlayerNumber.ToString() : "";
            P2 = Team.Count > 1 ? Team[1].PlayerNumber.ToString() : "";
            P3 = Team.Count > 2 ? Team[2].PlayerNumber.ToString() : "";
            P4 = Team.Count > 3 ? Team[3].PlayerNumber.ToString() : "";
            P5 = Team.Count > 4 ? Team[4].PlayerNumber.ToString() : "";
            P6 = Team.Count > 5 ? Team[5].PlayerNumber.ToString() : "";

            E1 = Enemy.Count > 0 ? Enemy[0].PlayerNumber.ToString() : "";
            E2 = Enemy.Count > 1 ? Enemy[1].PlayerNumber.ToString() : "";
            E3 = Enemy.Count > 2 ? Enemy[2].PlayerNumber.ToString() : "";
            E4 = Enemy.Count > 3 ? Enemy[3].PlayerNumber.ToString() : "";
            E5 = Enemy.Count > 4 ? Enemy[4].PlayerNumber.ToString() : "";
            E6 = Enemy.Count > 5 ? Enemy[5].PlayerNumber.ToString() : "";
        }

        public bool TrySwapSubWithTeamByNumber(int subIndex, int teamPlayerNumber, out string error)
        {
            error = "";

            if (SubstitutionsUsed >= 6)
            {
                error = "No substitutions left (max 6 per game).";
                return false;
            }

            if (subIndex < 0 || subIndex >= Subs.Count)
            {
                error = "Invalid sub player.";
                return false;
            }

            var teamIndex = Team.ToList().FindIndex(p => p.PlayerNumber == teamPlayerNumber);
            if (teamIndex < 0)
            {
                error = "That player is not currently on court.";
                return false;
            }

            var temp = Team[teamIndex];
            Team[teamIndex] = Subs[subIndex];
            Subs[subIndex] = temp;

            SubstitutionsUsed++;

            Render();
            return true;
        }

        public void SaveSetStartSnapshot()
        {
            _startTeam = Team.Select(p => p).ToList();
            _startEnemy = Enemy.Select(p => p).ToList();
            _startSubs = Subs.Select(p => p).ToList();
        }

        public void ResetForNewSet()
        {
            Team.Clear();
            Enemy.Clear();
            Subs.Clear();

            foreach (var p in _startTeam) Team.Add(p);
            foreach (var p in _startEnemy) Enemy.Add(p);
            foreach (var p in _startSubs) Subs.Add(p);

            ResetMatchCounters();

            TeamScore = 0;
            EnemyScore = 0;
            LastRallyWon = false;
            IsHomeServing = false;
            Render();
        }

        partial void OnIsHomeServingChanged(bool value)
        {
            OnPropertyChanged(nameof(ShowHomeServeBall));
            OnPropertyChanged(nameof(ShowAwayServeBall));
        }

    }
}
