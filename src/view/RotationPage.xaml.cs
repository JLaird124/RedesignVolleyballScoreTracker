using VolleyballGameManager.src.viewmodel;

namespace VolleyballGameManager.src.view;

[QueryProperty(nameof(Players), "players")]
public partial class RotationPage : ContentPage
{
    private readonly RotationViewModel _vm;
    private bool _initialized;
    private string players = "";

    public RotationPage(RotationViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    public string Players
    {
        get => players;
        set
        {
            players = value;

            if (_initialized) return;

            if (_vm.State.Team.Count > 0) { _initialized = true; return; }

            _initialized = true;

            var json = Uri.UnescapeDataString(players);
            _vm.InitFromSelectedPlayersJson(json);
        }
    }
}
