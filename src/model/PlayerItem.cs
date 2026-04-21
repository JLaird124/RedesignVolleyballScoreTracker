using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace VolleyballGameManager.src.model
{
    public partial class PlayerItem : ObservableObject
    {
        public int PlayerNumber { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Position { get; set; } = "";

        public string FullName => $"{FirstName} {LastName}";

        [ObservableProperty] private bool isSelected;
    }
}
