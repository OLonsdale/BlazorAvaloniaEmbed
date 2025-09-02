
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Shared;

namespace AvaloniaApp;
public sealed class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public static AppBuilder Build()
        => AppBuilder.Configure<App>(); // Browser target: do not force Skia; platform provided by Avalonia.Browser

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is ISingleViewApplicationLifetime l)
            l.MainView = new MainView { DataContext = Shared.Bridge.Vm! };
        base.OnFrameworkInitializationCompleted();
    }
}
