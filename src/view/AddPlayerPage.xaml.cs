using VolleyballGameManager.src.viewmodel;

namespace VolleyballGameManager.src.view;

[QueryProperty(nameof(CoachId), "coachId")]
public partial class AddPlayerPage : ContentPage
{
    private readonly AddPlayerViewModel _vm;
    private string coachId = "";

    const uint AnimMs = 160;

    bool _menuOpen = false;

    public AddPlayerPage(AddPlayerViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        HideMenuInstant(); 
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        HideMenuInstant(); 
    }

    public string CoachId
    {
        get => coachId;
        set
        {
            coachId = value;
            if (int.TryParse(coachId, out var id))
            {
                _vm.CoachId = id;
                _ = _vm.LoadPlayersCommand.ExecuteAsync(id);
            }
        }
    }

    void HideMenuInstant()
    {
        _menuOpen = false;

        Drawer.IsVisible = false;
        Drawer.InputTransparent = true;
        Drawer.ZIndex = -10;

        Scrim.IsVisible = false;
        Scrim.InputTransparent = true;
        Scrim.Opacity = 0;
        Scrim.ZIndex = -5;
    }

    async void OnBurgerTapped(object sender, EventArgs e)
    {
        if (_menuOpen) await CloseMenuAsync();
        else await OpenMenuAsync();
    }

    async void OnScrimTapped(object sender, EventArgs e)
    {
        if (_menuOpen)
            await CloseMenuAsync();
    }

    async Task OpenMenuAsync()
    {
        _menuOpen = true;

        Drawer.ZIndex = 10;
        Drawer.IsVisible = true;
        Drawer.InputTransparent = false;

        Scrim.ZIndex = 5;
        Scrim.IsVisible = true;
        Scrim.InputTransparent = false;

        await Scrim.FadeTo(0.35, AnimMs, Easing.CubicOut);
    }

    async Task CloseMenuAsync()
    {
        _menuOpen = false;

        await Scrim.FadeTo(0, AnimMs, Easing.CubicIn);
        HideMenuInstant();
    }
}
