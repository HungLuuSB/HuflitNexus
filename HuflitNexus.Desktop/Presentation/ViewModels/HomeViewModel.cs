using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels;

public class HomeViewModel : ViewModelBase
{
    private readonly CourseService _courseService;
    private readonly MainViewModel _mainViewModel;

    private readonly PatternService _patternService;

    private bool _isLoading;

    public ObservableCollection<MoodleCourse> RecentCourses { get; } = new();
    public ObservableCollection<RawMoodleEvent> UpcomingEvents { get; } = new();

    public string CurrentDate => DateTime.Now.ToString("dddd, MMMM dd");

    public string Greeting => DateTime.Now.Hour < 12 ? "Good morning," :
        DateTime.Now.Hour < 18 ? "Good afternoon," : "Good evening,";

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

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
            if (e.PropertyName == nameof(MainViewModel.UserFullName)) OnPropertyChanged(nameof(UserGreetingName));
        };
    }

    public async Task LoadAsync()
    {
        if (RecentCourses.Count > 0 && UpcomingEvents.Count > 0) return; // Only load once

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
            standardCourse.CourseBitmap =
                _patternService.GeneratePattern(standardCourse.FullName, standardCourse.PatternColor);

            RecentCourses.Add(standardCourse);
        }

        // Get Upcoming Events
        var calendarResponse = await _courseService.GetActionEventsByTimesortAsync(
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            10); // Fetch next 5 events

        UpcomingEvents.Clear();
        if (calendarResponse?.Events != null)
            foreach (var ev in calendarResponse.Events)
                UpcomingEvents.Add(ev);

        IsLoading = false;
    }

    /// <summary>
    ///     Handles the action when a user clicks on an upcoming deadline/event card.
    ///     Fetches the real CourseModule from the course contents to ensure precise IDs and Dates.
    /// </summary>
    /// <param name="ev">The raw Moodle event payload.</param>
    public async Task OpenEventCommand(RawMoodleEvent? ev)
    {
        if (ev == null || ev.Course == null)
        {
            Console.WriteLine("[WARN] HomeViewModel: Event or Course context is null.");
            return;
        }

        Console.WriteLine($"[INFO] HomeViewModel: Fetching real module for Event: {ev.Name} (CMID: {ev.Instance})");

        // Turn on the progress bar at the top of the Home View
        IsLoading = true;

        try
        {
            // 1. Fetch the full course content sections
            var courseContents = await _courseService.GetCourseContentAsync(ev.Course.Id);

            // 2. Find the exact module. 
            // In calendar events, 'ev.Instance' actually matches the Course Module ID (cmid)
            var targetModule = courseContents
                .SelectMany(section => section.Modules)
                .FirstOrDefault(mod => mod.Id == ev.Instance);

            if (targetModule == null)
            {
                Console.WriteLine(
                    $"[ERROR] HomeViewModel: Could not locate CMID {ev.Instance} in Course {ev.Course.Id}");
                return;
            }

            // 3. Construct parent course for generic modules that might need it
            var parentCourse = new MoodleCourse
            {
                Id = ev.Course.Id,
                FullName = ev.Course.FullName,
                ShortName = ev.Course.ShortName
            };

            // 4. Navigate using the REAL, fully-populated module!
            switch (targetModule.ModuleName?.ToLowerInvariant())
            {
                case "assign":
                    _mainViewModel.NavigateToAssignmentDetail(targetModule);
                    break;

                case "quiz":
                    _mainViewModel.NavigateToQuizDetail(targetModule);
                    break;

                case "chat":
                case "forum":
                case "resource":
                case "url":
                case "folder":
                case "page":
                    _mainViewModel.NavigateToModuleDetail(targetModule, parentCourse);
                    break;

                default:
                    Console.WriteLine($"[WARN] HomeViewModel: Unhandled module type '{targetModule.ModuleName}'.");
                    _mainViewModel.NavigateToModuleDetail(targetModule, parentCourse);
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] HomeViewModel: Failed to route event. Details: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task OpenCourseCommand(MoodleCourse course)
    {
        if (course == null) return;

        _ = _courseService.TriggerCourseViewAsync(course.Id);
        _mainViewModel.NavigateToCourseDetail(course);
    }
}