using System;
using System.IO;
using Avalonia;
using HuflitNexus.Desktop.Core.Services;

namespace HuflitNexus.Desktop;

internal class Program

{
    [STAThread]
    public static int Main(string[] args)

    {
// --- RAW TOKEN DEBUGGER ---

// This will dump the exact launch arguments to a file in your home directory (e.g., ~/HuflitNexus_Debug.txt)

        var logPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "HuflitNexus_Debug.txt");

        var logContent =
            $"[{DateTime.Now:HH:mm:ss}] App Launched. Args count: {args.Length}. Args: {string.Join(" ", args)}\n";

        File.AppendAllText(logPath, logContent);

// --------------------------


        Console.WriteLine("[APP LOG] MODULE: Program | ACTION: Application Startup | STATUS: EXECUTING");


// 1. Initialize the Single Instance Router

        using var router = new SingleInstanceRouter();

        var isPrimary = router.CheckAndAcquireLock();


// 2. Handle Secondary Instance (Browser Redirect)

        if (!isPrimary)

        {
            if (args.Length > 0 && args[0].StartsWith("huflitclient://", StringComparison.OrdinalIgnoreCase))

            {
                Console.WriteLine(
                    "[APP LOG] MODULE: Program | ACTION: Forwarding Deep Link to Primary Instance | STATUS: EXECUTING");

// Wait synchronously to ensure the IPC message is sent before the process dies

                router.SendUrlToPrimaryAsync(args[0]).GetAwaiter().GetResult();
            }

            else

            {
                Console.WriteLine(
                    "[APP LOG] MODULE: Program | ACTION: Secondary Instance detected without valid args | STATUS: SKIPPED");
            }


            Console.WriteLine("[APP LOG] MODULE: Program | ACTION: Terminating Secondary Instance | STATUS: SUCCESS");

            return 0; // Gracefully exit
        }


// 3. Handle Primary Instance Initialization

        Console.WriteLine("[APP LOG] MODULE: Program | ACTION: Primary Instance Verified | STATUS: SUCCESS");


        var protocolService = new ProtocolRegistrationService();

        protocolService.Register();


// Store the router instance in the App context so the UI can subscribe to the DeepLinkReceived event

        App.InstanceRouter = router;


// 4. Launch the Avalonia Application

        try

        {
            return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        catch (Exception ex)

        {
            Console.WriteLine(
                $"[APP LOG] MODULE: Program | ACTION: Fatal Application Crash | STATUS: FAILED | ERROR: {ex.Message}");

            return 1;
        }
    }


// Avalonia configuration, do not remove; also used by visual designer.

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
    }
}