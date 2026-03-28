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
    #region View-Specific Models for Tree Structure

    public class CourseNode : ViewModelBase
    {
        public string CourseName { get; set; } = string.Empty;
        public ObservableCollection<SectionNode> Sections { get; set; } = new();
    }

    public class SectionNode : ViewModelBase
    {
        public string SectionName { get; set; } = string.Empty;
        public ObservableCollection<LibraryFile> Files { get; set; } = new();
    }

    public class LibraryFile
    {
        public ModuleContent Content { get; set; } = new();
        public string CourseName { get; set; } = string.Empty; 
    }

    #endregion

    public class LibraryViewModel : ViewModelBase
    {
        private readonly CourseService _courseService;
        private bool _isLoading;
        private string _searchQuery = string.Empty;

        public ObservableCollection<CourseNode> CourseTree { get; } = new();
        public ObservableCollection<CourseNode> FilteredCourseTree { get; } = new();

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                SetProperty(ref _searchQuery, value);
                FilterFiles();
            }
        }

        public LibraryViewModel(CourseService courseService)
        {
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
        }

        public async Task LoadAsync()
        {
            if (CourseTree.Any() || IsLoading) return;

            IsLoading = true;
            FilteredCourseTree.Clear();
            CourseTree.Clear();

            try
            {
                var courses = await _courseService.GetActiveCoursesAsync();
                
                foreach (var course in courses)
                {
                    var courseNode = new CourseNode { CourseName = course.FullName };
                    var contents = await _courseService.GetCourseContentAsync(course.Id);
                    
                    foreach (var section in contents)
                    {
                        var sectionNode = new SectionNode { SectionName = section.Name };

                        foreach (var module in section.Modules)
                        {
                            if (module.ModuleName == "resource" && module.Contents != null)
                            {
                                foreach (var content in module.Contents)
                                {
                                    if (content.MimeType != "directory") 
                                    {
                                        sectionNode.Files.Add(new LibraryFile
                                        {
                                            Content = content,
                                            CourseName = course.FullName
                                        });
                                    }
                                }
                            }
                        }

                        if (sectionNode.Files.Any())
                        {
                            courseNode.Sections.Add(sectionNode);
                        }
                    }

                    if (courseNode.Sections.Any())
                    {
                        CourseTree.Add(courseNode);
                    }
                }
                
                FilterFiles(); // Initial population of the filtered tree
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void FilterFiles()
        {
            FilteredCourseTree.Clear();

            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                foreach (var node in CourseTree)
                {
                    FilteredCourseTree.Add(node);
                }
                return;
            }

            var query = SearchQuery.ToLowerInvariant();

            foreach (var courseNode in CourseTree)
            {
                var filteredSections = new ObservableCollection<SectionNode>();
                foreach (var sectionNode in courseNode.Sections)
                {
                    var filteredFiles = sectionNode.Files
                        .Where(f => f.Content.FileName.ToLowerInvariant().Contains(query))
                        .ToList();

                    if (filteredFiles.Any())
                    {
                        var newSectionNode = new SectionNode { SectionName = sectionNode.SectionName };
                        foreach(var file in filteredFiles)
                        {
                            newSectionNode.Files.Add(file);
                        }
                        filteredSections.Add(newSectionNode);
                    }
                }

                if (courseNode.CourseName.ToLowerInvariant().Contains(query) || filteredSections.Any())
                {
                    var newCourseNode = new CourseNode { CourseName = courseNode.CourseName };
                    
                    if (courseNode.CourseName.ToLowerInvariant().Contains(query))
                    {
                         foreach(var section in courseNode.Sections)
                         {
                             newCourseNode.Sections.Add(section);
                         }
                    }
                    else
                    {
                        foreach(var section in filteredSections)
                        {
                            newCourseNode.Sections.Add(section);
                        }
                    }
                    FilteredCourseTree.Add(newCourseNode);
                }
            }
        }

        public async Task OpenFileCommand(LibraryFile file)
        {
            if (file == null || string.IsNullOrWhiteSpace(file.Content.FileUrl)) return;

            string token = await _courseService.GetSavedTokenAsync();
            string downloadUrl = $"{file.Content.FileUrl}&token={token}";

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = downloadUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] LibraryViewModel: Native ShellExecute failed. {ex.Message}");

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    try
                    {
                        Process.Start("xdg-open", downloadUrl);
                    }
                    catch (Exception linuxEx)
                    {
                        Console.WriteLine($"[ERROR] LibraryViewModel: Linux fallback failed. {linuxEx.Message}");
                    }
                }
            }
        }
    }
}