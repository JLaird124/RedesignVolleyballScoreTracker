namespace VolleyballGameManager.src.view;

using VolleyballGameManager.src.viewmodel;

[QueryProperty(nameof(CoachId), "coachId")]
public partial class PlayersPage : ContentPage
{
    private readonly PlayersViewModel _vm;
    private string coachId = "";

    const uint AnimMs = 220;
    bool _menuOpen = false;

    public PlayersPage(PlayersViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var w = Drawer.Width > 0 ? Drawer.Width : Drawer.WidthRequest;
        Drawer.TranslationX = -w;

        Scrim.Opacity = 0;
        Scrim.IsVisible = false;

        _menuOpen = false;
    }

    public string CoachId
    {
        get => coachId;
        set
        {
            coachId = value;

            if (int.TryParse(coachId, out var id))
                _ = _vm.LoadPlayersCommand.ExecuteAsync(id);

            _vm.CoachId = id;
        }
    }

    async void OnBurgerTapped(object sender, EventArgs e)
        => await ToggleMenuAsync();

    async void OnScrimTapped(object sender, EventArgs e)
    {
        if (_menuOpen)
            await ToggleMenuAsync();
    }

    async Task ToggleMenuAsync()
    {
        var w = Drawer.Width > 0 ? Drawer.Width : Drawer.WidthRequest;

        _menuOpen = !_menuOpen;

        if (_menuOpen)
        {
            Scrim.IsVisible = true;

            var scrimTask = Scrim.FadeTo(0.35, AnimMs, Easing.CubicOut);
            var drawerTask = Drawer.TranslateTo(0, 0, AnimMs, Easing.CubicOut);
            await Task.WhenAll(scrimTask, drawerTask);
        }
        else
        {
            var scrimTask = Scrim.FadeTo(0, AnimMs, Easing.CubicIn);
            var drawerTask = Drawer.TranslateTo(-w, 0, AnimMs, Easing.CubicIn);
            await Task.WhenAll(scrimTask, drawerTask);

            Scrim.IsVisible = false;
        }
    }
}
