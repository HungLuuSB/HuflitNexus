using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    /// <summary>
    /// Manages the logic for the academic calendar, including month navigation
    /// and event aggregation from the Moodle API.
    /// </summary>
    public class CalendarViewModel : ViewModelBase
    {
        private readonly CourseService _courseService;
        private DateTime _currentMonth;

        /// <summary>
        /// Gets the 42-day grid collection bound to the UniformGrid UI.
        /// </summary>
        public ObservableCollection<CalendarDay> Days { get; } = new ObservableCollection<CalendarDay>();

        /// <summary>
        /// Gets the formatted Month and Year for the header (e.g., "March 2026").
        /// </summary>
        public string MonthYearText => _currentMonth.ToString("MMMM yyyy");

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarViewModel"/> class.
        /// </summary>
        /// <param name="courseService">Service for fetching Moodle assignments and deadlines.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="courseService"/> is null.</exception>
        public CalendarViewModel(CourseService courseService)
        {
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
            _currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        }

        /// <summary>
        /// Asynchronously loads the calendar data for the currently selected month.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task LoadAsync()
        {
            await BuildCalendarAsync();
        }

        /// <summary>
        /// Builds the calendar grid for the current month, populating it with events.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task BuildCalendarAsync()
        {
            Days.Clear();
            
            // Calculate the start of the 7x6 grid
            DateTime firstDayOfMonth = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
            int offset = (int)firstDayOfMonth.DayOfWeek;
            DateTime startDate = firstDayOfMonth.AddDays(-offset);

            // Fetch events from service
            var allEvents = await _courseService.GetAllDeadlinesAsync();

            for (int i = 0; i < 42; i++)
            {
                DateTime date = startDate.AddDays(i);
                var day = new CalendarDay
                {
                    Date = date,
                    IsCurrentMonth = date.Month == _currentMonth.Month,
                    IsToday = date.Date == DateTime.Today
                };

                // Type-safe filtering for deadlines
                var dayEvents = allEvents.Where(e => e.DueDate.Date == date.Date);
                foreach (CalendarEvent ev in dayEvents)
                {
                    day.Events.Add(ev);
                }

                Days.Add(day);
            }
            
            OnPropertyChanged(nameof(MonthYearText));
        }

        /// <summary>
        /// Navigates to the next calendar month and refreshes the calendar grid.
        /// </summary>
        public void NextMonth() 
        { 
            _currentMonth = _currentMonth.AddMonths(1); 
            _ = BuildCalendarAsync(); 
        }

        /// <summary>
        /// Navigates to the previous calendar month and refreshes the calendar grid.
        /// </summary>
        public void PreviousMonth() 
        { 
            _currentMonth = _currentMonth.AddMonths(-1); 
            _ = BuildCalendarAsync(); 
        }
    }
}