using Microsoft.Extensions.DependencyInjection;
using VolleyballGameManager.src.view;

namespace VolleyballGameManager
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }

    }
}