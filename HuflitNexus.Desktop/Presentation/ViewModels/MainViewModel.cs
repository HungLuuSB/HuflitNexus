using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    /// <summary>
    /// The primary orchestration controller for the application's main window.
    /// Manages top-level navigation, user profile state, and global authentication events.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly CourseService _courseService;
        private readonly UserService _userService;
        
        // --- Observable State ---
        private string _statusMessage = "Waiting for Authentication...";
        private object? _currentPage;
        private string _userFullName = "Undefined";
        private Bitmap? _profileBitmap;
        
        private bool _isSettingsOpen;
        private SettingsViewModel _settingsViewModel;
        
        public SettingsViewModel SettingsVM => _settingsViewModel;

        public bool IsSettingsOpen
        {
            get => _isSettingsOpen;
            set => SetProperty(ref _isSettingsOpen, value);
        }

        /// <summary>
        /// Collection of courses bound to the UI ListBox/ItemsControl.
        /// </summary>
        public ObservableCollection<MoodleCourse> Courses { get; } = new ObservableCollection<MoodleCourse>();

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }
        
        public object? CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }
        
        public Bitmap? ProfileBitmap
        {
            get => _profileBitmap;
            set => SetProperty(ref _profileBitmap, value);
        }
        
        public string UserFullName
        {
            get => _userFullName;
            set => SetProperty(ref _userFullName, value);
        }

        /// <summary>
        /// Maintains the history of active ViewModels to preserve state and scroll position during back navigation.
        /// </summary>
        private readonly Stack<ViewModelBase> _navigationStack = new();

        /// <summary>
        /// Initializes a new instance of the MainViewModel.
        /// </summary>
        public MainViewModel(CourseService courseService, UserService userService)
        {
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _settingsViewModel = App.Services?.GetRequiredService<SettingsViewModel>() ?? throw new Exception("SettingsVM not found");
            
            _ = InitializeUserProfileAsync();
            Dispatcher.UIThread.Post(() => 
            {
                NavigateToHome();
            });
        }

        #region Initialization & Profile Data

        /// <summary>
        /// Asynchronously fetches the authenticated user's profile and downloads their avatar.
        /// </summary>
        private async Task InitializeUserProfileAsync()
        {
            var profile = await _userService.GetUserProfileAsync();
            if (profile != null)
            {
                UserFullName = profile.FullName;
        
                if (!string.IsNullOrEmpty(profile.UserPictureUrl))
                {
                    using var httpClient = new HttpClient();
                    var bytes = await httpClient.GetByteArrayAsync(profile.UserPictureUrl);
                    using var stream = new MemoryStream(bytes);
                    ProfileBitmap = new Bitmap(stream);
                }
            }
        }

        #endregion

        #region Navigation Stack (Back Button Support)

        /// <summary>
        /// Pops the previous ViewModel from the navigation stack and restores it as the active page.
        /// </summary>
        public void GoBack()
        {
            if (_navigationStack.Count > 0)
            {
                var previousPage = _navigationStack.Pop();
                Console.WriteLine($"[INFO] MainViewModel: Navigating back to {previousPage.GetType().Name}.");
                CurrentPage = previousPage;
            }
            else
            {
                Console.WriteLine("[WARN] MainViewModel: Navigation stack is empty. Cannot go back.");
            }
        }

        #endregion

        #region Primary Root Navigation (Sidebar Links)

        /// <summary>
        /// Transitions to the Home dashboard view. Clears the back stack.
        /// </summary>
        public async void NavigateToHome()
        {
            _navigationStack.Clear(); // Root navigation resets history
            var vm = App.Services?.GetRequiredService<HomeViewModel>();
            if (vm != null)
            {
                CurrentPage = vm;
                await ExecuteWithLoadingAsync(() => vm.LoadAsync());
            }
        }

        /// <summary>
        /// Transitions to the main Course List view. Clears the back stack.
        /// </summary>
        public async void NavigateToCourses()
        {
            _navigationStack.Clear(); // Root navigation resets history
            var vm = App.Services?.GetRequiredService<CourseListViewModel>();
            if (vm != null)
            {
                CurrentPage = vm;
                await ExecuteWithLoadingAsync(() => vm.LoadAsync());
            }
        }
        
        /// <summary>
        /// Transitions to the main Calendar view. Clears the back stack.
        /// </summary>
        public async void NavigateToCalendar()
        {
            _navigationStack.Clear(); // Root navigation resets history
            var vm = App.Services?.GetRequiredService<CalendarViewModel>();
            if (vm != null)
            {
                CurrentPage = vm;
                await ExecuteWithLoadingAsync(() => vm.LoadAsync());
            }
        }

        /// <summary>
        /// Transitions to the App Settings view. Clears the back stack.
        /// </summary>
        public void NavigateToSettings()
        {
            _navigationStack.Clear(); // Root navigation resets history
            var vm = App.Services?.GetRequiredService<SettingsViewModel>();
            if (vm != null)
            {
                Console.WriteLine("[INFO] MainViewModel: Navigating to Settings.");
                CurrentPage = vm;
            }
        }
        
        public async void NavigateToUserProfile()
        {
            _navigationStack.Clear(); // Root navigation resets history
            var vm = App.Services?.GetRequiredService<UserProfileViewModel>();
            if (vm != null)
            {
                Console.WriteLine("[INFO] MainViewModel: Navigating to UserProfile.");
                CurrentPage = vm;
                await ExecuteWithLoadingAsync(() => vm.LoadAsync());
            }
        }

        public async void NavigateToMessages()
        {
            _navigationStack.Clear(); // Root navigation resets history
            var vm = App.Services?.GetRequiredService<MessagesViewModel>();
            if (vm != null)
            {
                Console.WriteLine("[INFO] MainViewModel: Navigating to Messages.");
                CurrentPage = vm;
                await ExecuteWithLoadingAsync(() => vm.LoadConversationsAsync());
            }
        }
        
        public async void NavigateToLibrary()
        {
            _navigationStack.Clear(); // Root navigation resets history
            var vm = App.Services?.GetRequiredService<LibraryViewModel>();
            if (vm != null)
            {
                Console.WriteLine("[INFO] MainViewModel: Navigating to Library.");
                CurrentPage = vm;
                await ExecuteWithLoadingAsync(() => vm.LoadAsync());
            }
        }
        
        public async void NavigateToPdfReader(string url, string fileName, int moduleId)
        {
            var vm = App.Services?.GetRequiredService<PdfReaderViewModel>();
            if (vm != null)
            {
                if (CurrentPage is ViewModelBase current) _navigationStack.Push(current);

                CurrentPage = vm;
                // Now we pass all 3 arguments!
                await vm.LoadRemotePdfAsync(url, fileName, moduleId); 
            }
        }
        
        public async void NavigateToNotebook()
        {
            _navigationStack.Clear(); 
            var vm = App.Services?.GetRequiredService<NotebookViewModel>();
            if (vm != null)
            {
                CurrentPage = vm;
                await ExecuteWithLoadingAsync(() => vm.LoadAsync());
            }
        }

        #endregion

        #region Deep Detail Navigation (Drill-down Links)

        /// <summary>
        /// Transitions to the Course Detail layout, pushing the current list state to the back stack.
        /// </summary>
        public void NavigateToCourseDetail(MoodleCourse course)
        {
            if (course == null) throw new ArgumentNullException(nameof(course));

            if (CurrentPage is ViewModelBase currentPageBase) _navigationStack.Push(currentPageBase);
            
            Console.WriteLine($"[INFO] MainViewModel: Constructing CourseDetailViewModel for {course.FullName}.");
            CurrentPage = new CourseDetailViewModel(_courseService, course);
        }

        /// <summary>
        /// Transitions to the native Module Detail layout for reading resources.
        /// </summary>
        public void NavigateToModuleDetail(CourseModule module, MoodleCourse parentCourse)
        {
            if (module == null) throw new ArgumentNullException(nameof(module));

            if (CurrentPage is ViewModelBase currentPageBase) _navigationStack.Push(currentPageBase);
            
            Console.WriteLine($"[INFO] MainViewModel: Constructing ModuleDetailViewModel for {module.Name}.");
            CurrentPage = new ModuleDetailViewModel(module, parentCourse, _courseService);
        }

        /// <summary>
        /// Transitions to the Assignment Submission layout for interactive uploads.
        /// </summary>
        public void NavigateToAssignmentDetail(CourseModule module)
        {
            if (module == null) throw new ArgumentNullException(nameof(module));

            if (CurrentPage is ViewModelBase currentPageBase) _navigationStack.Push(currentPageBase);
            
            Console.WriteLine($"[INFO] MainViewModel: Constructing AssignmentDetailViewModel for {module.Name}.");
            CurrentPage = new AssignmentDetailViewModel(module, _courseService);
        }
        
        /// <summary>
        /// Transitions to the Quiz Dashboard layout for password entry and attempt history.
        /// </summary>
        public void NavigateToQuizDetail(CourseModule module)
        {
            if (module == null) throw new ArgumentNullException(nameof(module));

            // Save the current page to the back stack
            if (CurrentPage is ViewModelBase currentPageBase) _navigationStack.Push(currentPageBase);
            
            Console.WriteLine($"[INFO] MainViewModel: Constructing QuizDetailViewModel for {module.Name}.");
            
            // Set the active page to the new Quiz ViewModel
            CurrentPage = new QuizDetailViewModel(module, _courseService);
        }
        
        public void NavigateToActiveQuiz(QuizAttempt attempt, CourseModule module)
        {
            if (CurrentPage is ViewModelBase currentPageBase) _navigationStack.Push(currentPageBase);
            CurrentPage = new ActiveQuizViewModel(attempt, module, _courseService);
        }
        
        #endregion

        #region Utility Methods
        
        public void ToggleSettings()
        {
            IsSettingsOpen = !_isSettingsOpen;
            Console.WriteLine($"[INFO] MainViewModel: Settings Overlay is now {(IsSettingsOpen ? "Open" : "Closed")}.");
        }

        /// <summary>
        /// Helper method to ensure the IsLoading progress bar is correctly marshaled to the UI thread during async operations.
        /// </summary>
        private async Task ExecuteWithLoadingAsync(Func<Task> action)
        {
            await Dispatcher.UIThread.InvokeAsync(() => IsLoading = true);
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MainViewModel: Async execution failed. {ex.Message}");
            }
            finally
            {
                await Dispatcher.UIThread.InvokeAsync(() => IsLoading = false);
            }
        }

        /// <summary>
        /// Launches the system's default web browser to the university's Moodle authentication gateway.
        /// </summary>
        public void OpenLoginInBrowser()
        {
            Console.WriteLine("[INFO] MainViewModel: Launching browser for Moodle Authentication.");

            string passport = Guid.NewGuid().ToString("N");
            string loginUrl = $"https://courses.huflit.edu.vn/admin/tool/mobile/launch.php?service=moodle_mobile_app&passport={passport}&urlscheme=huflitclient";

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = loginUrl,
                    UseShellExecute = true
                });
                StatusMessage = "Browser opened. Waiting for authentication...";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARN] MainViewModel: Native ShellExecute failed. {ex.Message}");

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    try
                    {
                        Process.Start("xdg-open", loginUrl);
                        StatusMessage = "Browser opened via xdg-open fallback.";
                    }
                    catch (Exception linuxEx)
                    {
                        Console.WriteLine($"[ERROR] MainViewModel: Linux fallback failed. {linuxEx.Message}");
                        StatusMessage = "Failed to launch browser.";
                    }
                }
            }
        }

        #endregion
    }
}