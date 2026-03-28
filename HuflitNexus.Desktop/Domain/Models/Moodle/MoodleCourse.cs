using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Avalonia.Media.Imaging;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    /// <summary>
    /// Represents a single course object returned by the Moodle core_course_get_enrolled_courses_by_timeline_classification API.
    /// </summary>
    public class MoodleCourse : INotifyPropertyChanged
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("fullname")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("shortname")]
        public string ShortName { get; set; } = string.Empty;

        [JsonPropertyName("idnumber")]
        public string IdNumber { get; set; } = string.Empty;

        [JsonPropertyName("summary")]
        public string Summary { get; set; } = string.Empty;

        [JsonPropertyName("summaryformat")]
        public int SummaryFormat { get; set; }

        [JsonPropertyName("startdate")]
        public long StartDateUnix { get; set; }

        [JsonPropertyName("enddate")]
        public long EndDateUnix { get; set; }

        [JsonPropertyName("visible")]
        public bool Visible { get; set; }

        [JsonPropertyName("showactivitydates")]
        public bool ShowActivityDates { get; set; }

        [JsonPropertyName("showcompletionconditions")]
        public bool? ShowCompletionConditions { get; set; }

        [JsonPropertyName("fullnamedisplay")]
        public string FullNameDisplay { get; set; } = string.Empty;

        [JsonPropertyName("viewurl")]
        public string ViewUrl { get; set; } = string.Empty;

        [JsonPropertyName("progress")]
        public double? Progress { get; set; }

        [JsonPropertyName("hasprogress")]
        public bool HasProgress { get; set; }

        [JsonPropertyName("isfavourite")]
        public bool IsFavourite { get; set; }

        [JsonPropertyName("hidden")]
        public bool Hidden { get; set; }

        [JsonPropertyName("timeaccess")]
        public long? TimeAccessUnix { get; set; }

        [JsonPropertyName("showshortname")]
        public bool ShowShortName { get; set; }

        [JsonPropertyName("coursecategory")]
        public string CourseCategory { get; set; } = string.Empty;
        
        [JsonPropertyName("courseimage")]
        public string? CourseImageUrl { get; set; }
        
        private Bitmap? _courseBitmap;
        
        /// <summary>
        /// The downloaded raster image. Setting this triggers a UI refresh.
        /// </summary>
        [JsonIgnore]
        public Bitmap? CourseBitmap
        {
            get => _courseBitmap;
            set
            {
                if (SetProperty(ref _courseBitmap, value))
                {
                    // Notify that ShowGeoPattern has also changed state
                    OnPropertyChanged(nameof(ShowGeoPattern));
                }
            }
        }

        /// <summary>
        /// Determines if the GeoPattern should be rendered.
        /// </summary>
        [JsonIgnore]
        public bool ShowGeoPattern => CourseBitmap == null;

        /// <summary>
        /// Returns a consistent brand color based on the Course ID.
        /// </summary>
        [JsonIgnore]
        public string PatternColor => GetDeterministicColor();


        // --- LOGIC & BOILERPLATE ---

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        private string GetDeterministicColor()
        {
            // Samples from your modern UI palette
            string[] colors = { "#4318FF", "#01B574", "#EE5D50", "#FFB547", "#007ACC" };
            return colors[Id % colors.Length];
        }
    }
}