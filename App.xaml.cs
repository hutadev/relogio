using System.Windows;

namespace Relogio;

public partial class App : Application
{
    private Mutex? _mutex;

    protected override void OnStartup(StartupEventArgs e)
    {
        _mutex = new Mutex(true, "RelogioDesktopUnico", out var novo);
        if (!novo)
        {
            Shutdown();
            return;
        }
        base.OnStartup(e);
    }
}
