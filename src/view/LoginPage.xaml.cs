using VolleyballGameManager.src.viewmodel;

namespace VolleyballGameManager.src.view;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}