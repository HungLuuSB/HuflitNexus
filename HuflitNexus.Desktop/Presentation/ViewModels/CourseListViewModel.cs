using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Numerics;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class CourseListViewModel : ViewModelBase
    {
        private readonly CourseService _courseService;
        private readonly PatternService _patternService;
        private const int PageSize = 9;
        private bool _canNavigateNext = true;
        private string _selectedClassification = "inprogress";
        private bool _isPerformingLoad = false;
        private int _totalCourses = 0;
        private int _currentOffset = 0;
        private int _nextOffsetFromApi = 0;
        
        private Avalonia.Vector _scrollPosition;

        /// <summary>
        /// Captures and restores the physical scroll offset of the course grid.
        /// </summary>
        public Avalonia.Vector ScrollPosition
        {
            get => _scrollPosition;
            set => SetProperty(ref _scrollPosition, value);
        }

        private bool _canNavigatePrevious;
        public bool CanNavigatePrevious
        {
            get => _canNavigatePrevious;
            set => SetProperty(ref _canNavigatePrevious, value);
        }
        public int TotalCourses
        {
            get => _totalCourses;
            set => SetProperty(ref _totalCourses, value);
        }

        public string PaginationStatus => 
            $"{Math.Min(CurrentPage * PageSize + 1, TotalCourses)}-{Math.Min((CurrentPage + 1) * PageSize, TotalCourses)} of {TotalCourses}";
        
        public string SelectedClassification
        {
            get => _selectedClassification;
            set 
            {
                if (SetProperty(ref _selectedClassification, value))
                {
                    // Reset everything before loading the new category
                    ResetPagination();
                    _ = LoadAsync(); 
                }
            }
        }

        private int _currentPage = 0;
        public int CurrentPage
        {
            get => _currentPage;
            set { if (SetProperty(ref _currentPage, value)) _ = LoadAsync(); }
        }
        
        public bool CanNavigateNext
        {
            get => _canNavigateNext;
            set => SetProperty(ref _canNavigateNext, value);
        }
        
        public void SetClassification(string classification)
        {
            SelectedClassification = classification;
        }
        public ObservableCollection<MoodleCourse> Courses { get; } = new();
        
        public CourseListViewModel(CourseService courseService, PatternService patternService)
        {
            _courseService = courseService;
            _patternService = patternService;
        }

        private int _moodleNextOffset = 0; 
        private readonly Stack<int> _offsetHistory = new(); // For the 'Previous' button
        
        public void ResetPagination()
        {
            _currentOffset = 0;
            _nextOffsetFromApi = 0;
            _offsetHistory.Clear();
            CurrentPage = 0; // Back to Page 1 UI
            CanNavigatePrevious = false;
            CanNavigateNext = true; // Assume there might be data
        }

        public async Task LoadAsync()
        {
            if (_isPerformingLoad) return;
            _isPerformingLoad = true;

            try 
            {
                IsLoading = true;
        
                // Use PageSize 9 as we discussed for the 3x3 grid
                var response = await _courseService.GetTimelineCoursesAsync(
                    SelectedClassification, 9, _currentOffset);

                if (response != null)
                {
                    await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() => {
                        Courses.Clear();
                        foreach (var c in response.Courses) {
                            c.CourseBitmap = _patternService.GeneratePattern(c.FullName, c.PatternColor);
                            Courses.Add(c);
                        }
                    });

                    _nextOffsetFromApi = response.NextOffset;

                    // THE KILL SWITCH FOR INFINITE PAGES:
                    // If we got fewer than 9 courses, there is NO Page 2.
                    // If Moodle says NextOffset is 0, there is NO Page 2.
                    CanNavigateNext = response.Courses.Count == 9 && _nextOffsetFromApi > 0;
            
                    CanNavigatePrevious = _offsetHistory.Count > 0;
            
                    Console.WriteLine($"[DEBUG] Loaded {response.Courses.Count} courses. CanNext: {CanNavigateNext}");
                }
            }
            finally 
            {
                IsLoading = false;
                _isPerformingLoad = false;
            }
        }

        public void NextPage()
        {
            if (!CanNavigateNext) return;
        
            _offsetHistory.Push(_currentOffset);
            _currentOffset = _nextOffsetFromApi;
            CurrentPage++; // Update the UI "Page 1" to "Page 2"
            
            _ = LoadAsync();
        }
        
        public void PreviousPage()
        {
            if (_offsetHistory.Count == 0) return;
        
            _currentOffset = _offsetHistory.Pop();
            if (CurrentPage > 0) CurrentPage--; // Update UI "Page 2" to "Page 1"
            
            _ = LoadAsync();
        }
        

        private async Task DownloadCourseImagesAsync(IEnumerable<MoodleCourse> courses)
        {
            using var httpClient = new HttpClient();
            foreach (var course in courses)
            {
                if (string.IsNullOrWhiteSpace(course.CourseImageUrl)) continue;
        
                // Ensure standard web formats per your requirement
                bool isValidFormat = course.CourseImageUrl.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || 
                                     course.CourseImageUrl.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
        
                if (!isValidFormat) continue;

                try 
                {
                    byte[] imageBytes = await httpClient.GetByteArrayAsync(course.CourseImageUrl);
                    using var stream = new System.IO.MemoryStream(imageBytes);
                    var bitmap = new Bitmap(stream);

                    // CRITICAL: Property changes that affect the UI MUST be assigned on the UI Thread
                    await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        course.CourseBitmap = bitmap;
                    });
            
                    Console.WriteLine($"[APP LOG] MODULE: CourseListViewModel | ACTION: Course {course.Id} Image Loaded");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[APP LOG] MODULE: CourseListViewModel | ACTION: Image Download Error | ID: {course.Id} | ERROR: {ex.Message}");
                }
            }
        }
        
        /// <summary>
        /// Executes the navigation sequence to transition the application state to the detailed view of the selected course.
        /// </summary>
        /// <param name="selectedCourse">The MoodleCourse instance bound to the interacted UI element.</param>
        /// <exception cref="ArgumentNullException">Thrown when the selected course parameter is null.</exception>
        public void OpenCourse(MoodleCourse selectedCourse)
        {
            if (selectedCourse == null)
            {
                throw new ArgumentNullException(nameof(selectedCourse), "Cannot navigate to a null course instance.");
            }

            Console.WriteLine($"[INFO] CourseListViewModel: Initiating navigation to course ID {selectedCourse.Id}.");

            // Implementation note: This assumes a static App or DI container approach to reach the MainViewModel.
            // Adjust the retrieval mechanism based on your specific Dependency Injection setup (e.g., using Ioc.Default).
            if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                if (desktop.MainWindow?.DataContext is MainViewModel mainViewModel)
                {
                    mainViewModel.NavigateToCourseDetail(selectedCourse);
                }
                else
                {
                    Console.WriteLine("[ERROR] CourseListViewModel: Failed to resolve MainViewModel from application context.");
                }
            }
        }
    }
}