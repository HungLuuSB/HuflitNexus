using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class CourseDetailViewModel : ViewModelBase // Assuming ViewModelBase implements INotifyPropertyChanged
    {
        private readonly CourseService _courseService;
        private MoodleCourse _course;
        
        private Avalonia.Vector _scrollPosition;

        /// <summary>
        /// Captures and restores the physical scroll offset of the course grid.
        /// </summary>
        public Avalonia.Vector ScrollPosition
        {
            get => _scrollPosition;
            set => SetProperty(ref _scrollPosition, value);
        }
        private bool _isLoading;

        public MoodleCourse Course 
        { 
            get => _course; 
            set => SetProperty(ref _course, value); 
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ObservableCollection<CourseSection> Sections { get; } = new();

        public CourseDetailViewModel(CourseService courseService, MoodleCourse course)
        {
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
            _course = course ?? throw new ArgumentNullException(nameof(course));
            _ = LoadContentAsync();
        }

        /// <summary>
        /// Fetches and populates the course sections, filtering out empty ones.
        /// </summary>
        public async Task LoadContentAsync()
        {
            IsLoading = true;
            try
            {
                var content = await _courseService.GetCourseContentAsync(Course.Id);
                Sections.Clear();
                foreach (var section in content.Where(s => s.Modules.Any()))
                {
                    Sections.Add(section);
                }
            }
            finally 
            { 
                IsLoading = false; 
            }
        }

        
        /// <summary>
        /// Intercepts the module interaction and routes the payload to the appropriate native rendering engine.
        /// </summary>
        /// <param name="module">The target course module to open.</param>
        public void OpenModule(CourseModule module)
        {
            if (module == null) return;

            Console.WriteLine($"[INFO] CourseDetailViewModel: Routing {module.ModuleName} to native renderer.");

            if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                if (desktop.MainWindow?.DataContext is MainViewModel mainViewModel)
                {
                    // THE ROUTING BRANCH:
                    if (module.ModuleName.Equals("assign", StringComparison.OrdinalIgnoreCase))
                    {
                        mainViewModel.NavigateToAssignmentDetail(module);
                    }
                    else if (module.ModuleName.Equals("quiz", StringComparison.OrdinalIgnoreCase))
                    {
                        // NEW: Route quizzes to the Quiz Dashboard
                        mainViewModel.NavigateToQuizDetail(module); 
                    }
                    else
                    {
                        // Fallback: Treat everything else as a standard file/resource
                        mainViewModel.NavigateToModuleDetail(module, this.Course);
                    }
                }
            }
        }
    }
}