
using VolleyballGameManager.src.view;

namespace VolleyballGameManager
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("players", typeof(PlayersPage));
            Routing.RegisterRoute("addplayer", typeof(AddPlayerPage));
            Routing.RegisterRoute("rotation", typeof(RotationPage));
            Routing.RegisterRoute("subs", typeof(SubsPage));

        }
    }
}
