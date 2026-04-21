using Microsoft.Extensions.Logging;
using VolleyballGameManager.src.services;
using VolleyballGameManager.src.view;
using VolleyballGameManager.src.viewmodel;
using Microsoft.Maui.Handlers;

#if ANDROID
using Android.Content.Res;
using AndroidX.AppCompat.Widget;
#endif

namespace VolleyballGameManager
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()

                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
#if ANDROID

CheckBoxHandler.Mapper.AppendToMapping("CustomTint", (handler, view) =>
{
    if (handler.PlatformView is AppCompatCheckBox cb)
    {
        var green = Android.Graphics.Color.ParseColor("#0E6F67");
        var white = Android.Graphics.Color.ParseColor("#FFFFFF");

        int[][] states =
        {
            new[] { -Android.Resource.Attribute.StateChecked },
            new[] {  Android.Resource.Attribute.StateChecked }
        };

        int[] colors = { white, green };

        cb.ButtonTintList = new ColorStateList(states, colors);
    }
});
#endif

            var connStr = "Host=10.0.2.2;Port=5432;Database=Volleyball;Username=postgres;Password=3154";


            builder.Services.AddSingleton(new DbService(connStr));

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<PlayersViewModel>();
            builder.Services.AddTransient<PlayersPage>();
            builder.Services.AddTransient<AddPlayerViewModel>();
            builder.Services.AddTransient<AddPlayerPage>();
            builder.Services.AddTransient<RotationViewModel>();
            builder.Services.AddTransient<RotationPage>();
            builder.Services.AddSingleton<MatchState>();
            builder.Services.AddTransient<SubsViewModel>();
            builder.Services.AddTransient<SubsPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
