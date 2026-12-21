using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ShEC.UMS.App.WinUI;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : MauiWinUIApplication
{

    private static System.Threading.Mutex? _instanceMutex;

    private static void EnsureSingleInstance()
    {
        _instanceMutex = new System.Threading.Mutex(
            true,
            @"Local\ShEC.UMS.Desktop.Session.v1",
            out var isFirstInstance);

        if (!isFirstInstance)
        {
            _instanceMutex.Dispose();
            _instanceMutex = null;

            System.Environment.Exit(0);
        }
    }

	/// <summary>
	/// Initializes the singleton application object.  This is the first line of authored code
	/// executed, and as such is the logical equivalent of main() or WinMain().
	/// </summary>
	public App()
	{
        EnsureSingleInstance();
		this.InitializeComponent();
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}

