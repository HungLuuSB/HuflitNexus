using System;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class HomeCalendarEventViewModel : ViewModelBase
    {
        private readonly RawMoodleEvent _event;

        public HomeCalendarEventViewModel(RawMoodleEvent ev)
        {
            _event = ev ?? throw new ArgumentNullException(nameof(ev));
        }

        public string Name => _event.Name;
        public string CourseFullName => _event.Course?.FullName ?? "Unknown Course";
        public DateTime DueDateTime => DateTimeOffset.FromUnixTimeSeconds(_event.Timesort).LocalDateTime;
        public string FormattedDueDate => DueDateTime.ToString("dd/MM/yyyy HH:mm");
        public bool IsOverdue => DueDateTime < DateTime.Now;
        public string EventType => _event.Modulename; // e.g., "assign", "quiz"
    }
}