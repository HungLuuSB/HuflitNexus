using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        private readonly CourseService _courseService;
        private readonly MainViewModel _mainViewModel;
        
        private readonly PatternService _patternService;
        
        private bool _isLoading;

        public ObservableCollection<MoodleCourse> RecentCourses { get; } = new();

        public string CurrentDate => DateTime.Now.ToString("dddd, MMMM dd");
        public string Greeting => DateTime.Now.Hour < 12 ? "Good morning," : DateTime.Now.Hour < 18 ? "Good afternoon," : "Good evening,";

        public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }
        
        public string UserGreetingName 
        {
            get 
            {
                if (string.IsNullOrEmpty(_mainViewModel.UserFullName) || _mainViewModel.UserFullName == "Undefined")
                    return "Student";
                
                var parts = _mainViewModel.UserFullName.Trim().Split(' ');
                return parts[^1]; 
            }
        }

        public HomeViewModel(CourseService courseService, MainViewModel mainViewModel, PatternService patternService)
        {
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
            _mainViewModel = mainViewModel ?? throw new ArgumentNullException(nameof(mainViewModel));
            _patternService = patternService ?? throw new ArgumentNullException(nameof(patternService));
            
            _mainViewModel.PropertyChanged += (s, e) => 
            {
                if (e.PropertyName == nameof(MainViewModel.UserFullName))
                {
                    OnPropertyChanged(nameof(UserGreetingName));
                }
            };
        }
        
        public async Task LoadAsync()
        {
            if (RecentCourses.Count > 0) return;

            IsLoading = true;
            
            // Get the lightweight Recent Courses from Moodle
            var recentCourses = await _courseService.GetRecentCoursesAsync();
            
            RecentCourses.Clear();
            
            foreach (var recent in recentCourses) 
            {
                // Map it to a full MoodleCourse so we can use the Bitmap property
                var standardCourse = new MoodleCourse
                {
                    Id = recent.Id,
                    ShortName = recent.ShortName,
                    FullName = recent.FullName
                };

                // Generate the beautiful GeoPattern image exactly like CourseListViewModel does!
                standardCourse.CourseBitmap = _patternService.GeneratePattern(standardCourse.FullName, standardCourse.PatternColor);

                RecentCourses.Add(standardCourse);
            }
            IsLoading = false;
        }

        public async Task OpenCourseCommand(MoodleCourse course)
        {
            if (course == null) return;

            _ = _courseService.TriggerCourseViewAsync(course.Id);
            _mainViewModel.NavigateToCourseDetail(course);
        }
    }
}