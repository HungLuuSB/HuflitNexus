using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class ModuleDetailViewModel : ViewModelBase
    {
        private readonly CourseModule _module;
        private readonly MoodleCourse _parentCourse;
        private readonly CourseService _courseService;
        
        private Avalonia.Vector _scrollPosition;

        /// <summary>
        /// Captures and restores the physical scroll offset of the course grid.
        /// </summary>
        public Avalonia.Vector ScrollPosition
        {
            get => _scrollPosition;
            set => SetProperty(ref _scrollPosition, value);
        }

        public CourseModule Module => _module;
        public MoodleCourse ParentCourse => _parentCourse;
        public ObservableCollection<ModuleContent> AttachedFiles { get; } = new();

        /// <summary>
        /// Initializes a new instance of the ModuleDetailViewModel with the required services.
        /// </summary>
        public ModuleDetailViewModel(CourseModule module, MoodleCourse parentCourse, CourseService courseService)
        {
            _module = module ?? throw new ArgumentNullException(nameof(module));
            _parentCourse = parentCourse ?? throw new ArgumentNullException(nameof(parentCourse));
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));

            InitializeContent();
        }

        private void InitializeContent()
        {
            if (_module.Contents == null) return;
            foreach (var content in _module.Contents)
            {
                AttachedFiles.Add(content);
            }
        }

        /// <summary>
        /// Authenticates and executes the native system viewer for the selected file payload.
        /// </summary>
        /// <param name="file">The specific file content to open.</param>
        public async void OpenFile(ModuleContent file)
        {
            if (file == null || string.IsNullOrWhiteSpace(file.FileUrl)) return;

            Console.WriteLine($"[INFO] ModuleDetailViewModel: Preparing to open {file.FileName}");

            string token = await _courseService.GetSavedTokenAsync();
            
            // CRITICAL FIX: Dynamic query string separator
            string separator = file.FileUrl.Contains('?') ? "&" : "?";
            string targetUrl = $"{file.FileUrl}{separator}token={token}";

            ExecuteSystemBrowser(targetUrl);
        }

        private void ExecuteSystemBrowser(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ModuleDetailViewModel: ShellExecute failed. {ex.Message}");
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    Process.Start("xdg-open", url);
                }
            }
        }
    }
}