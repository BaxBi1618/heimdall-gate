using System.Windows;
using HeimdallGate.Core;
using HeimdallGate.UI;

namespace HeimdallGate;


public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            SafetyService.LogError("Unhandled UI exception", args.Exception);
            args.Handled = true;
            Shutdown();
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            SafetyService.LogError("Unhandled domain exception", args.ExceptionObject as Exception);
        };

        bool byPass = SafetyService.ShouldBypassStartup();
        if (byPass == true)
        {
            Shutdown();
            return;
        }

        var config = ConfigService.Load();
        if (config == null)
        {
            Shutdown();
            return;
        }

        var windowManager = new WindowManager(config);
        windowManager.ShowAll();

    }

}

