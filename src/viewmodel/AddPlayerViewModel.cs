
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using System;
using System.Collections.Generic;
using System.Text;
using VolleyballGameManager.src.services;

namespace VolleyballGameManager.src.viewmodel
{
    public partial class AddPlayerViewModel : PlayersViewModel
    {
        [ObservableProperty] private string firstName = "";
        [ObservableProperty] private string lastName = "";
        [ObservableProperty] private string playerNumberText = "";
        [ObservableProperty] private bool isCaptain;
        [ObservableProperty] private string medicalInfo = "";

        [ObservableProperty] private bool isAU;
        [ObservableProperty] private bool isMB;
        [ObservableProperty] private bool isDia;
        [ObservableProperty] private bool isL;
        [ObservableProperty] private bool isZ;

        public AddPlayerViewModel(DbService db) : base(db) { }

        private string? GetSelectedPosition()
        {
            if (IsAU) return "AU";
            if (IsMB) return "MB";
            if (IsDia) return "Dia";
            if (IsL) return "L";
            if (IsZ) return "Z";
            return null;
        }

        [RelayCommand]
        private async Task Save()
        {
            ErrorMessage = "";

            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                ErrorMessage = "First and second name are required.";
                return;
            }

            if (!int.TryParse(PlayerNumberText, out var playerNumber))
            {
                ErrorMessage = "Player number must be a valid number.";
                return;
            }

            var pos = GetSelectedPosition();
            if (pos is null)
            {
                ErrorMessage = "Please select a position.";
                return;
            }

            try
            {
                await _db.InsertPlayerAsync(
                    CoachId,
                    playerNumber,
                    FirstName.Trim(),
                    LastName.Trim(),
                    pos,
                    IsCaptain,
                    string.IsNullOrWhiteSpace(MedicalInfo) ? null : MedicalInfo.Trim());

                FirstName = "";
                LastName = "";
                PlayerNumberText = "";
                MedicalInfo = "";
                IsCaptain = false;
                IsAU = IsMB = IsDia = IsL = IsZ = false;

                await LoadPlayers(CoachId);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Save failed: {ex.Message}";
            }
        }
    }
}