using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class QuizDetailViewModel : ViewModelBase
    {
        private readonly CourseModule _quizModule;
        private readonly CourseService _courseService;

        private bool _isLoading = true;
        private bool _isPasswordRequired;
        private string _quizPassword = string.Empty;
        private string _statusMessage = string.Empty;
        private bool _canStartQuiz;
        private Avalonia.Vector _scrollPosition;

        /// <summary>
        /// Captures and restores the physical scroll offset of the course grid.
        /// </summary>
        public Avalonia.Vector ScrollPosition
        {
            get => _scrollPosition;
            set => SetProperty(ref _scrollPosition, value);
        }
        
        // NEW STATE VARIABLES
        private QuizAttempt? _activeAttempt;
        private string _actionText = "Start Attempt";

        public CourseModule Quiz => _quizModule;
        public ObservableCollection<QuizAttempt> PastAttempts { get; } = new();

        public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }
        public bool IsPasswordRequired { get => _isPasswordRequired; set => SetProperty(ref _isPasswordRequired, value); }
        public string QuizPassword { get => _quizPassword; set => SetProperty(ref _quizPassword, value); }
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        public bool CanStartQuiz { get => _canStartQuiz; set => SetProperty(ref _canStartQuiz, value); }
        public string ActionText { get => _actionText; set => SetProperty(ref _actionText, value); }

        public QuizDetailViewModel(CourseModule module, CourseService courseService)
        {
            _quizModule = module ?? throw new ArgumentNullException(nameof(module));
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));

            _ = InitializeQuizDashboardAsync();
        }

        private async Task InitializeQuizDashboardAsync()
        {
            IsLoading = true;
            StatusMessage = "Checking access requirements...";

            // 1. Check if a password or other restriction applies
            var accessInfo = await _courseService.GetQuizAccessInfoAsync(_quizModule.Instance);
            
            if (accessInfo != null)
            {
                if (accessInfo.PreventAccessReasons?.Count > 0)
                {
                    StatusMessage = string.Join("\n", accessInfo.PreventAccessReasons);
                    CanStartQuiz = false;
                }
                else
                {
                    IsPasswordRequired = accessInfo.IsPasswordRequired;
                    CanStartQuiz = true;
                    StatusMessage = string.Empty;
                }
            }

            // 2. Load Past Attempts
            var attempts = await _courseService.GetUserAttemptsAsync(_quizModule.Instance);
            PastAttempts.Clear();
            foreach (var attempt in attempts)
            {
                PastAttempts.Add(attempt);
            }

            // 3. THE AUTO-ROUTER: Check for an "InProgress" attempt
            _activeAttempt = PastAttempts.FirstOrDefault(a => 
                a.State != null && a.State.Equals("inprogress", StringComparison.OrdinalIgnoreCase));
            
            if (_activeAttempt != null)
            {
                ActionText = "Continue Attempt";
                IsPasswordRequired = false; // Resuming rarely requires re-entering the password
                CanStartQuiz = true;
                StatusMessage = "Resuming your active attempt...";

                // Hijack the UI Thread to instantly route to the Active Quiz Engine
                if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                {
                    if (desktop.MainWindow?.DataContext is MainViewModel mainViewModel)
                    {
                        await Dispatcher.UIThread.InvokeAsync(() => 
                        {
                            mainViewModel.NavigateToActiveQuiz(_activeAttempt, _quizModule);
                        });
                    }
                }
                
                IsLoading = false;
                return; // Stop processing the dashboard
            }

            IsLoading = false;
        }

        public async Task StartAttemptAsync()
        {
            // Route 1: The user clicked "Continue Attempt" after navigating backwards
            if (_activeAttempt != null)
            {
                if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                    desktop.MainWindow?.DataContext is MainViewModel mainViewModel)
                {
                    mainViewModel.NavigateToActiveQuiz(_activeAttempt, _quizModule);
                }
                return;
            }

            // Route 2: Starting a brand new attempt
            if (IsPasswordRequired && string.IsNullOrWhiteSpace(QuizPassword))
            {
                StatusMessage = "Please enter the quiz password.";
                return;
            }

            IsLoading = true;
            StatusMessage = "Starting attempt...";

            var attempt = await _courseService.StartAttemptAsync(_quizModule.Instance, QuizPassword);

            if (attempt != null)
            {
                StatusMessage = "Attempt started successfully!";
                
                if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                    desktop.MainWindow?.DataContext is MainViewModel mainViewModel)
                {
                    mainViewModel.NavigateToActiveQuiz(attempt, _quizModule);
                }
            }
            else
            {
                StatusMessage = "Failed to start attempt. Incorrect password or network error.";
            }
            
            IsLoading = false;
        }
    }
}