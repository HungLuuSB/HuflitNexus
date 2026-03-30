using System;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Core.Security;
using HuflitNexus.Desktop.Core.Services;
using HuflitNexus.Desktop.Domain.Interfaces;
using HuflitNexus.Desktop.Infrastructure.Networking;
using HuflitNexus.Desktop.Presentation.ViewModels;

namespace HuflitNexus.Desktop
{
    public partial class App : Avalonia.Application
    {
        public static IServiceProvider Services { get; private set; } = null!;
        public static SingleInstanceRouter? InstanceRouter { get; set; }

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            Log("Framework Initialization", "EXECUTING");
            
            ConfigureServices();
            InitializeTheme();
            SetupMainWindow();

            base.OnFrameworkInitializationCompleted();
        }

        private void ConfigureServices()
        {
            var services = new ServiceCollection();
            
            // Core Services
            services.AddSingleton<SecureStorageService>();
            services.AddSingleton<ThemeService>();
            services.AddHttpClient<IMoodleRepository, MoodleRepository>();
            
            // Business Logic
            services.AddTransient<CourseService>();
            services.AddTransient<UserService>();
            services.AddTransient<PatternService>();
            services.AddTransient<MessageService>();
            services.AddTransient<NoteService>();

            
            // ViewModels
            services.AddTransient<HomeViewModel>();
            services.AddTransient<CourseListViewModel>();
            services.AddTransient<PdfReaderViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<CalendarViewModel>();
            services.AddTransient<UserProfileViewModel>();
            services.AddTransient<MessagesViewModel>();
            services.AddTransient<LibraryViewModel>();
            services.AddSingleton<MainViewModel>();
            services.AddTransient<NotebookViewModel>();
            
            // Views
            services.AddTransient<MainWindow>();

            Services = services.BuildServiceProvider();
        }

        private void InitializeTheme()
        {
            var themeService = Services.GetRequiredService<ThemeService>();
            themeService.Initialize(); // or LoadSavedTheme() depending on your ThemeService
        }

        private void SetupMainWindow()
        {
            if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop) 
                return;

            var mainWindow = Services.GetRequiredService<MainWindow>();
            desktop.MainWindow = mainWindow;

            SetupDeepLinkHandling();
        }

        private void SetupDeepLinkHandling()
        {
            if (InstanceRouter == null) return;
            
            InstanceRouter.DeepLinkReceived += async (_, args) =>
            {
                Log("Deep Link Received", "EXECUTING", $"URL: {args.Url}");
                
                var token = ParseMoodleToken(args.Url);
                if (string.IsNullOrWhiteSpace(token))
                {
                    Log("Deep Link Parsing", "FAILED", "Invalid Token Format");
                    return;
                }

                await SaveTokenAsync(token);
            };
        }

        private static async Task SaveTokenAsync(string token)
        {
            try
            {
                var secureStorage = Services.GetRequiredService<SecureStorageService>();
                await secureStorage.SaveTokenAsync(new MoodleAuthData
                {
                    Token = token,
                    AcquiredAt = DateTime.UtcNow
                });
                
                Log("Deep Link Token Saved", "SUCCESS");
            }
            catch (Exception ex)
            {
                Log("Token Save", "FAILED", ex.Message);
            }
        }

        /// <summary>
        /// Parses the incoming custom URI to extract the Moodle authentication token.
        /// Format: huflitclient://token=[Base64] -> decoded: app_id:::token:::other
        /// </summary>
        private static string ParseMoodleToken(string url)
        {
            Log("Parsing Raw URL", "EXECUTING", $"URL: {url}");
            
            try
            {
                // Extract payload after "://"
                var schemeIndex = url.IndexOf("://", StringComparison.Ordinal);
                if (schemeIndex == -1)
                {
                    Log("Token Parsing", "FAILED", "Missing Scheme Separator");
                    return string.Empty;
                }

                var payload = url[(schemeIndex + 3)..];
                
                // Remove "token=" prefix if present
                if (payload.StartsWith("token=", StringComparison.OrdinalIgnoreCase))
                {
                    payload = payload[6..];
                }

                // Decode Base64
                var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
                Log("Payload Decoded", "SUCCESS", $"Content: {decoded}");

                // Extract middle part from "app_id:::token:::other" format
                if (!decoded.Contains(":::")) return decoded;
                
                var parts = decoded.Split(":::", StringSplitOptions.None);
                if (parts.Length < 2) return decoded;
                
                var token = parts[1];
                Log("Final Token Parsed", "SUCCESS", $"Token: {token}");
                
                return token;
            }
            catch (FormatException ex)
            {
                Log("Token Parsing (Base64)", "FAILED", ex.Message);
                return string.Empty;
            }
            catch (Exception ex)
            {
                Log("Token Parsing Exception", "FAILED", ex.Message);
                return string.Empty;
            }
        }

        private static void Log(string action, string status, string? details = null)
        {
            var message = $"[APP LOG] MODULE: App | ACTION: {action} | STATUS: {status}";
            if (!string.IsNullOrEmpty(details))
            {
                message += $" | {details}";
            }
            Console.WriteLine(message);
        }
    }
}