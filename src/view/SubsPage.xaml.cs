using VolleyballGameManager.src.viewmodel;

namespace VolleyballGameManager.src.view;

public partial class SubsPage : ContentPage
{
    public SubsPage(SubsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
