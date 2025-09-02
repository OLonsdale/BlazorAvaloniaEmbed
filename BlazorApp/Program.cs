using Avalonia;
using Avalonia.Browser;
using Avalonia.Browser.Blazor;
using Avalonia.Logging;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Shared;

namespace BlazorApp;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<BlazorApp.App>("#app");
        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
        builder.Services.AddSingleton<SchedulerVm>();

        var host = builder.Build();
        Bridge.Vm ??= host.Services.GetRequiredService<SchedulerVm>();

        AppDomain.CurrentDomain.FirstChanceException += (_, e) =>
            Console.Error.WriteLine("[FirstChance] " + e.Exception);
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Console.Error.WriteLine("[Unobserved] " + e.Exception);
            e.SetObserved();
        };
        
        foreach (var a in AppDomain.CurrentDomain.GetAssemblies()
                     .Where(a => a.GetName().Name!.StartsWith("Skia") ||
                                 a.GetName().Name!.StartsWith("HarfBuzz") ||
                                 a.GetName().Name!.StartsWith("Avalonia")))
            Console.WriteLine(a.GetName());
        
        try
        {
            await BlazorAppBuilder.StartBlazorAppAsync(
                AvaloniaApp.App.Build()
                    .LogToTrace(LogEventLevel.Debug),
                new BrowserPlatformOptions());
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Avalonia startup failed: " + ex);
            throw;
        }

        await host.RunAsync();
    }
}