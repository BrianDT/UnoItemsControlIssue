namespace Vssl.UnoItemsControlIssue;

using System.Threading.Tasks;
using Uno.UI.Hosting;

public class Program
{
    private static App _app;

    public static async Task Main(string[] args)
    {
        App.InitializeLogging();

        var host = UnoPlatformHostBuilder.Create()
            .App(() => new App())
            .UseWebAssembly()
            .Build();

        await host.RunAsync();
    }
}
