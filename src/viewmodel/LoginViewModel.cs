using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VolleyballGameManager.src.services;

namespace VolleyballGameManager.src.viewmodel
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly DbService _db;

        [ObservableProperty] private string trainerNumberText = "";
        [ObservableProperty] private string errorMessage = "";

        public LoginViewModel(DbService db) => _db = db;

        [RelayCommand]
        private async Task Login()
        {
            ErrorMessage = "";

            if (!int.TryParse(TrainerNumberText, out var trainerNumber))
            {
                ErrorMessage = "Please enter a valid number.";
                return;
            }

            bool ok;
            try
            {
                ok = await _db.TrainerExistsAsync(trainerNumber);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"DB connection failed: {ex.Message}";
                return;
            }

            if (!ok)
            {
                ErrorMessage = "No matching trainer found.";
                return;
            }

            await Shell.Current.GoToAsync($"addplayer?coachId={trainerNumber}");
        }
    }
}
