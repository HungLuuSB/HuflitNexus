using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;


namespace HuflitNexus.Desktop.Core.Services;

/// <summary>
///     Handles the dynamic registration of the custom URI scheme at the operating system level.
///     Supports Windows 11 (via reg.exe) and GNOME/Arch Linux (via .desktop and xdg-mime).
/// </summary>
public class ProtocolRegistrationService

{
    private const string Scheme = "huflitclient";

    private const string DesktopFileName = "huflitnexus.desktop";


    /// <summary>
    ///     Detects the current operating system and executes the respective protocol registration.
    /// </summary>
    public void Register()

    {
        Console.WriteLine(
            "[APP LOG] MODULE: ProtocolRegistrationService | ACTION: OS Detection | STATUS: EXECUTING");


// Retrieves the absolute path to the currently running executable

        var executablePath = Process.GetCurrentProcess().MainModule?.FileName;


        if (string.IsNullOrWhiteSpace(executablePath))

        {
            Console.WriteLine(
                "[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Executable path resolution | STATUS: FAILED");

            return;
        }


        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            RegisterWindows(executablePath);

        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            RegisterLinux(executablePath);

        else
            Console.WriteLine(
                "[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Unsupported OS | STATUS: SKIPPED");
    }


    /// <summary>
    ///     Registers the URI scheme in the Windows Registry using native reg.exe commands.
    /// </summary>
    /// <param name="executablePath">The absolute path to the application executable.</param>
    private void RegisterWindows(string executablePath)

    {
        Console.WriteLine(
            "[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Windows Registry Modification | STATUS: EXECUTING");


        try

        {
// Command 1: Create the base key and set the default value

            ExecuteCommand("reg", $"add \"HKCU\\Software\\Classes\\{Scheme}\" /ve /d \"URL:{Scheme}\" /f");

// Command 2: Mark it as a URL Protocol

            ExecuteCommand("reg", $"add \"HKCU\\Software\\Classes\\{Scheme}\" /v \"URL Protocol\" /d \"\" /f");

// Command 3: Set the shell open command, passing the URL as the first argument (%1)

            ExecuteCommand("reg",
                $"add \"HKCU\\Software\\Classes\\{Scheme}\\shell\\open\\command\" /ve /d \"\\\"{executablePath}\\\" \\\"%1\\\"\" /f");


            Console.WriteLine(
                "[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Windows Registry Modification | STATUS: SUCCESS");
        }

        catch (Exception ex)

        {
            Console.WriteLine(
                $"[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Windows Registry Modification | STATUS: FAILED | ERROR: {ex.Message}");
        }
    }


    /// <summary>
    ///     Registers the URI scheme in GNOME/Arch Linux using XDG MIME specifications.
    /// </summary>
    /// <param name="executablePath">The absolute path to the application executable.</param>
    private void RegisterLinux(string executablePath)

    {
        Console.WriteLine(
            "[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Linux XDG Registration | STATUS: EXECUTING");


        try

        {
            var localAppDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".local", "share", "applications");


            if (!Directory.Exists(localAppDir)) Directory.CreateDirectory(localAppDir);


            var desktopFilePath = Path.Combine(localAppDir, DesktopFileName);


// Constructing the .desktop file content per FreeDesktop specifications

            var desktopFileContent = $"""

                                      [Desktop Entry]

                                      Name=HuflitNexus

                                      Exec={executablePath} %u

                                      Type=Application

                                      Terminal=false

                                      MimeType=x-scheme-handler/{Scheme};

                                      """;


            File.WriteAllText(desktopFilePath, desktopFileContent);

            Console.WriteLine(
                "[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Desktop file creation | STATUS: SUCCESS");


// Update the system MIME database to link the scheme to our newly created .desktop file

            ExecuteCommand("xdg-mime", $"default {DesktopFileName} x-scheme-handler/{Scheme}");

            ExecuteCommand("update-desktop-database", localAppDir);


            Console.WriteLine(
                "[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Linux XDG Registration | STATUS: SUCCESS");
        }

        catch (Exception ex)

        {
            Console.WriteLine(
                $"[APP LOG] MODULE: ProtocolRegistrationService | ACTION: Linux XDG Registration | STATUS: FAILED | ERROR: {ex.Message}");
        }
    }


    /// <summary>
    ///     Executes a hidden shell command synchronously.
    /// </summary>
    /// <param name="fileName">The executable to run (e.g., reg, xdg-mime).</param>
    /// <param name="arguments">The command-line arguments.</param>
    private void ExecuteCommand(string fileName, string arguments)

    {
        using var process = new Process();

        process.StartInfo.FileName = fileName;

        process.StartInfo.Arguments = arguments;

        process.StartInfo.UseShellExecute = false;

        process.StartInfo.CreateNoWindow = true;

        process.Start();

        process.WaitForExit();
    }
}