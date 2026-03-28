using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;
using System.Net;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    /// <summary>
    /// Orchestrates the state, file selection, and submission pipeline for Moodle assignments.
    /// </summary>
    public class AssignmentDetailViewModel : ViewModelBase
    {
        private readonly CourseModule _assignmentModule;
        private readonly CourseService _courseService;
        
        private string? _selectedFilePath;
        private bool _isSubmitting;
        private string _submissionStatus = "Not Submitted";
        private bool _hasFeedback;
        private string _feedbackGrade = string.Empty;
        private string _feedbackDate = string.Empty;
        private string _feedbackComments = string.Empty;

        public bool HasFeedback { get => _hasFeedback; set => SetProperty(ref _hasFeedback, value); }
        public string FeedbackGrade { get => _feedbackGrade; set => SetProperty(ref _feedbackGrade, value); }
        public string FeedbackDate { get => _feedbackDate; set => SetProperty(ref _feedbackDate, value); }
        public string FeedbackComments { get => _feedbackComments; set => SetProperty(ref _feedbackComments, value); }
        
        public ObservableCollection<ModuleContent> FeedbackFiles { get; } = new();
        
        private Avalonia.Vector _scrollPosition;

        /// <summary>
        /// Captures and restores the physical scroll offset of the course grid.
        /// </summary>
        public Avalonia.Vector ScrollPosition
        {
            get => _scrollPosition;
            set => SetProperty(ref _scrollPosition, value);
        }

        public CourseModule Assignment => _assignmentModule;

        public string? SelectedFilePath
        {
            get => _selectedFilePath;
            set 
            {
                if (SetProperty(ref _selectedFilePath, value))
                {
                    OnPropertyChanged(nameof(SelectedFileName));
                    OnPropertyChanged(nameof(HasSelectedFile));
                }
            }
        }

        public string SelectedFileName => string.IsNullOrWhiteSpace(_selectedFilePath) ? "No file selected" : Path.GetFileName(_selectedFilePath);
        
        public bool HasSelectedFile => !string.IsNullOrWhiteSpace(_selectedFilePath);

        public bool IsSubmitting
        {
            get => _isSubmitting;
            private set => SetProperty(ref _isSubmitting, value);
        }

        public string SubmissionStatus
        {
            get => _submissionStatus;
            private set => SetProperty(ref _submissionStatus, value);
        }
        
        private string _openedDate = "-";
        private string _dueDate = "-";
        private string _submissionState = "Loading...";
        private string _gradingStatus = "Loading...";
        private string _timeRemaining = "-";
        private string _lastModified = "-";
        
        private DateTimeOffset? _dueDateTime;

        public string OpenedDate { get => _openedDate; set => SetProperty(ref _openedDate, value); }
        public string DueDate { get => _dueDate; set => SetProperty(ref _dueDate, value); }
        public string SubmissionState { get => _submissionState; set => SetProperty(ref _submissionState, value); }
        public string GradingStatus { get => _gradingStatus; set => SetProperty(ref _gradingStatus, value); }
        public string TimeRemaining { get => _timeRemaining; set => SetProperty(ref _timeRemaining, value); }
        public string LastModified { get => _lastModified; set => SetProperty(ref _lastModified, value); }

        public AssignmentDetailViewModel(CourseModule module, CourseService courseService)
        {
            _assignmentModule = module ?? throw new ArgumentNullException(nameof(module));
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
            
            ExtractStaticDates();
            _ = LoadLiveStatusAsync(); // Fetch dynamic status on load
        }

        /// <summary>
        /// Parses the Open and Due dates provided in the initial timeline payload.
        /// </summary>
        private void ExtractStaticDates()
        {
            if (_assignmentModule.Dates == null) return;

            var openData = _assignmentModule.Dates.FirstOrDefault(d => d.DataId == "allowsubmissionsfromdate");
            var dueData = _assignmentModule.Dates.FirstOrDefault(d => d.DataId == "duedate");

            if (openData != null && openData.Timestamp > 0)
            {
                OpenedDate = DateTimeOffset.FromUnixTimeSeconds(openData.Timestamp).ToLocalTime().ToString("dddd, dd MMMM yyyy, h:mm tt");
            }

            if (dueData != null && dueData.Timestamp > 0)
            {
                _dueDateTime = DateTimeOffset.FromUnixTimeSeconds(dueData.Timestamp).ToLocalTime();
                DueDate = _dueDateTime.Value.ToString("dddd, dd MMMM yyyy, h:mm tt");
            }
        }
        
        private bool _isEditMode = true; // Defaults to true if no submission exists
        private bool _isSubmissionLocked = false;

        /// <summary>
        /// Gets the collection of files successfully submitted to the server.
        /// </summary>
        public ObservableCollection<ModuleContent> SubmittedFiles { get; } = new();

        /// <summary>
        /// Controls whether the file selection and upload UI is visible.
        /// </summary>
        public bool IsEditMode
        {
            get => _isEditMode;
            set => SetProperty(ref _isEditMode, value);
        }

        /// <summary>
        /// Controls whether the assignment is locked from further editing (e.g., graded or past cutoff).
        /// </summary>
        public bool IsSubmissionLocked
        {
            get => _isSubmissionLocked;
            set => SetProperty(ref _isSubmissionLocked, value);
        }

        /// <summary>
        /// Toggles the UI to allow overwriting the current submission.
        /// </summary>
        public void EnableEditMode()
        {
            if (!IsSubmissionLocked)
            {
                IsEditMode = true;
            }
        }

        /// <summary>
        /// Parses the submission plugins to extract any attached files.
        /// </summary>
        private void ExtractSubmittedFiles(AssignmentSubmissionDetails submission)
        {
            SubmittedFiles.Clear();

            if (submission.Plugins == null) return;

            var filePlugin = submission.Plugins.FirstOrDefault(p => p.Type == "file");
            if (filePlugin?.FileAreas != null)
            {
                foreach (var area in filePlugin.FileAreas)
                {
                    if (area.Files == null) continue;

                    foreach (var file in area.Files)
                    {
                        // Moodle sometimes returns empty directory structures; filter them out
                        if (!string.IsNullOrWhiteSpace(file.FileName) && file.FileName != ".")
                        {
                            SubmittedFiles.Add(file);
                        }
                    }
                }
            }

            // If files were found and the assignment is not locked, default to viewing mode
            if (SubmittedFiles.Count > 0)
            {
                IsEditMode = false;
            }
        }
        
        /// <summary>
        /// Fetches the live submission and grading status from the server.
        /// </summary>
        private async Task LoadLiveStatusAsync()
        {
            var statusResponse = await _courseService.GetAssignmentStatusAsync(_assignmentModule.Instance);

            if (statusResponse?.LastAttempt != null)
            {
                IsSubmissionLocked = statusResponse.LastAttempt.GradingStatus == "graded";

                // Format Grading Status
                GradingStatus = statusResponse.LastAttempt.GradingStatus switch
                {
                    "graded" => "Graded",
                    "notgraded" => "Not graded",
                    _ => statusResponse.LastAttempt.GradingStatus
                };

                // Format Submission Status
                if (statusResponse.LastAttempt.Submission != null)
                {
                    SubmissionState = statusResponse.LastAttempt.Submission.Status switch
                    {
                        "new" => "No submissions have been made yet",
                        "draft" => "Draft (not submitted)",
                        "submitted" => "Submitted for grading",
                        _ => statusResponse.LastAttempt.Submission.Status
                    };

                    // CRITICAL FIX: Sync the Header's Status text with the actual loaded state!
                    SubmissionStatus = statusResponse.LastAttempt.Submission.Status == "submitted" 
                        ? "Successfully Submitted" 
                        : "Not Submitted";

                    if (statusResponse.LastAttempt.Submission.TimeModified > 0)
                    {
                        LastModified = DateTimeOffset.FromUnixTimeSeconds(statusResponse.LastAttempt.Submission.TimeModified)
                                                     .ToLocalTime().ToString("dddd, dd MMMM yyyy, h:mm tt");
                    }
                    
                    ExtractSubmittedFiles(statusResponse.LastAttempt.Submission);
                }
                
                if (statusResponse?.Feedback != null)
                {
                    HasFeedback = true;
                
                    // Moodle provides a pre-formatted string (e.g., "8.50 / 10.00"), fallback to raw grade if missing
                    // Extract the raw string, then decode any HTML entities (like &nbsp;) into actual characters
                    string rawGrade = !string.IsNullOrWhiteSpace(statusResponse.Feedback.GradeForDisplay) 
                        ? statusResponse.Feedback.GradeForDisplay 
                        : statusResponse.Feedback.Grade?.Grade ?? "No Grade Recorded";

                    FeedbackGrade = WebUtility.HtmlDecode(rawGrade);

                    if (statusResponse.Feedback.Grade?.TimeModified > 0)
                    {
                        FeedbackDate = DateTimeOffset.FromUnixTimeSeconds(statusResponse.Feedback.Grade.TimeModified)
                            .ToLocalTime().ToString("dddd, dd MMMM yyyy, h:mm tt");
                    }

                    ExtractFeedbackPlugins(statusResponse.Feedback);
                }
                else
                {
                    HasFeedback = false;
                }
            }
        }
        
        /// <summary>
        /// Parses the feedback plugins to extract instructor comments and annotated files.
        /// </summary>
        private void ExtractFeedbackPlugins(AssignmentFeedback feedback)
        {
            FeedbackFiles.Clear();
            FeedbackComments = string.Empty;

            if (feedback.Plugins == null) return;

            // Extract Text Comments
            var commentsPlugin = feedback.Plugins.FirstOrDefault(p => p.Type == "comments");
            if (commentsPlugin?.EditorFields != null)
            {
                var commentField = commentsPlugin.EditorFields.FirstOrDefault(e => e.Name == "comments");
                if (commentField != null)
                {
                    FeedbackComments = commentField.Text;
                }
            }

            // Extract Annotated/Feedback Files
            var filePlugin = feedback.Plugins.FirstOrDefault(p => p.Type == "file");
            if (filePlugin?.FileAreas != null)
            {
                foreach (var area in filePlugin.FileAreas)
                {
                    if (area.Files == null) continue;
                    foreach (var file in area.Files)
                    {
                        if (!string.IsNullOrWhiteSpace(file.FileName) && file.FileName != ".")
                        {
                            FeedbackFiles.Add(file);
                        }
                    }
                }
            }
        }

        private void CalculateTimeRemaining(string? currentStatus)
        {
            if (!_dueDateTime.HasValue) return;

            if (currentStatus == "submitted")
            {
                TimeRemaining = "Assignment was submitted";
                return;
            }

            TimeSpan diff = _dueDateTime.Value - DateTimeOffset.Now;

            if (diff.TotalSeconds < 0)
            {
                TimeRemaining = $"Assignment is overdue by {Math.Abs(diff.Days)} days {Math.Abs(diff.Hours)} hours";
            }
            else
            {
                TimeRemaining = $"{diff.Days} days {diff.Hours} hours remaining";
            }
        }

        /// <summary>
        /// Executes the submission pipeline: validates file, uploads to draft, and links to assignment.
        /// </summary>
        public async Task SubmitAssignmentAsync()
        {
            if (string.IsNullOrWhiteSpace(SelectedFilePath) || !File.Exists(SelectedFilePath))
            {
                SubmissionStatus = "Error: Invalid file selection.";
                return;
            }

            IsSubmitting = true;
            SubmissionStatus = "Uploading draft...";

            try
            {
                // Phase 1: Upload to Draft Area via the Service
                var uploadResult = await _courseService.UploadDraftFileAsync(SelectedFilePath);
                
                if (uploadResult == null || uploadResult.ItemId == 0)
                {
                    SubmissionStatus = "Error: File upload rejected by server.";
                    return;
                }

                SubmissionStatus = "Saving submission...";

                // Phase 2: Link Draft to Assignment via the Service
                bool success = await _courseService.SaveAssignmentSubmissionAsync(_assignmentModule.Instance, uploadResult.ItemId);
                
                if (success)
                {
                    SubmissionStatus = "Successfully Submitted";
                    SelectedFilePath = null; // Clear local selection
                    await LoadLiveStatusAsync(); // Refresh the UI to pull down the newly submitted files
                }
                else
                {
                    SubmissionStatus = "Error: Failed to link submission.";
                }
            }
            catch (Exception ex)
            {
                SubmissionStatus = $"System Error: {ex.Message}";
            }
            finally
            {
                IsSubmitting = false;
            }
        }

        /// <summary>
        /// Receives the file path resolved by the View's native file picker dialog.
        /// </summary>
        /// <param name="filePath">The absolute path of the selected file.</param>
        public void SetSelectedFile(string filePath)
        {
            SelectedFilePath = filePath;
        }
        
        /// <summary>
        /// Opens a submitted file directly using the authenticated token, ensuring proper HTTP URL construction.
        /// </summary>
        public async void OpenSubmittedFile(ModuleContent file)
        {
            if (file == null || string.IsNullOrWhiteSpace(file.FileUrl)) return;

            string token = await _courseService.GetSavedTokenAsync();
            
            // CRITICAL FIX: Determine the correct query string separator
            string separator = file.FileUrl.Contains('?') ? "&" : "?";
            string targetUrl = $"{file.FileUrl}{separator}token={token}";

            Console.WriteLine($"[INFO] AssignmentDetailViewModel: Launching URL: {targetUrl}");

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo 
                { 
                    FileName = targetUrl, 
                    UseShellExecute = true 
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] AssignmentDetailViewModel: Process execution failed. Details: {ex.Message}");
                
                if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Linux))
                {
                    System.Diagnostics.Process.Start("xdg-open", targetUrl);
                }
            }
        }
    }
}