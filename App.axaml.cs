using System.Net.Http;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HubLink.Configuration;
using HubLink.Services;
using HubLink.ViewModels;
using HubLink.Views;

namespace HubLink;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var settings = SettingsLoader.Load();
            var api = new ShipmentApiService(new HttpClient(), settings);
            var viewModel = new MainViewModel(api);

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel,
            };

            // Load shipments as soon as the window opens (runs in the background).
            _ = viewModel.RefreshCommand.ExecuteAsync(null);
        }

        base.OnFrameworkInitializationCompleted();
    }
}