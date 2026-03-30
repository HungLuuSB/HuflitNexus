using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Avalonia;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class AssignmentDetailViewModel : ViewModelBase
    {
        private readonly CourseService _courseService;

        private bool _isSubmitting;
        private string _submissionStatus = "Loading status...";
        private bool _hasFeedback;
        private string _feedbackGrade = string.Empty;
        private string _feedbackDate = string.Empty;
        private string _feedbackComments = string.Empty;

        private bool _canSubmitFinal;

        public bool CanSubmitFinal
        {
            get => _canSubmitFinal;
            set => SetProperty(ref _canSubmitFinal, value);
        }

        public bool HasFeedback
        {
            get => _hasFeedback;
            set => SetProperty(ref _hasFeedback, value);
        }

        public string FeedbackGrade
        {
            get => _feedbackGrade;
            set => SetProperty(ref _feedbackGrade, value);
        }

        public string FeedbackDate
        {
            get => _feedbackDate;
            set => SetProperty(ref _feedbackDate, value);
        }

        public string FeedbackComments
        {
            get => _feedbackComments;
            set => SetProperty(ref _feedbackComments, value);
        }

        public ObservableCollection<ModuleContent> FeedbackFiles { get; } = new();

        private Vector _scrollPosition;

        public Vector ScrollPosition
        {
            get => _scrollPosition;
            set => SetProperty(ref _scrollPosition, value);
        }

        public CourseModule Assignment { get; }

        // --- WORKFLOW STATE PROPERTIES ---
        private bool _hasUnsavedChanges;
        private bool _isSubmissionLocked;

        public bool HasUnsavedChanges
        {
            get => _hasUnsavedChanges;
            set => SetProperty(ref _hasUnsavedChanges, value);
        }

        // Locked means the deadline passed or the professor graded it. Otherwise, it's always editable!
        public bool IsSubmissionLocked
        {
            get => _isSubmissionLocked;
            set => SetProperty(ref _isSubmissionLocked, value);
        }

        public bool IsEditable => !IsSubmissionLocked;

        // --- UNIFIED FILE COLLECTIONS ---
        public ObservableCollection<LocalFileItem> LocalStagedFiles { get; } = new();
        public ObservableCollection<ModuleContent> ServerFiles { get; } = new();

        public bool HasStagedFiles => LocalStagedFiles.Count > 0;
        public bool HasServerFiles => ServerFiles.Count > 0;
        public bool HasAnyFiles => HasStagedFiles || HasServerFiles;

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

        // --- DISPLAY FIELDS ---
        private string _openedDate = "-";
        private string _dueDate = "-";
        private string _submissionState = "Loading...";
        private string _gradingStatus = "Loading...";
        private string _timeRemaining = "-";
        private string _lastModified = "-";

        private DateTimeOffset? _dueDateTime;

        public string OpenedDate
        {
            get => _openedDate;
            set => SetProperty(ref _openedDate, value);
        }

        public string DueDate
        {
            get => _dueDate;
            set => SetProperty(ref _dueDate, value);
        }

        public string SubmissionState
        {
            get => _submissionState;
            set => SetProperty(ref _submissionState, value);
        }

        public string GradingStatus
        {
            get => _gradingStatus;
            set => SetProperty(ref _gradingStatus, value);
        }

        public string TimeRemaining
        {
            get => _timeRemaining;
            set => SetProperty(ref _timeRemaining, value);
        }

        public string LastModified
        {
            get => _lastModified;
            set => SetProperty(ref _lastModified, value);
        }

        public AssignmentDetailViewModel(CourseModule module, CourseService courseService)
        {
            Assignment = module ?? throw new ArgumentNullException(nameof(module));
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));

            ExtractStaticDates();
            _ = LoadLiveStatusAsync();
        }

        private void ExtractStaticDates()
        {
            if (Assignment.Dates == null) return;
            var openData = Assignment.Dates.FirstOrDefault(d => d.DataId == "allowsubmissionsfromdate");
            var dueData = Assignment.Dates.FirstOrDefault(d => d.DataId == "duedate");

            if (openData != null && openData.Timestamp > 0)
                OpenedDate = DateTimeOffset.FromUnixTimeSeconds(openData.Timestamp).ToLocalTime()
                    .ToString("dddd, dd MMMM yyyy, h:mm tt");

            if (dueData != null && dueData.Timestamp > 0)
            {
                _dueDateTime = DateTimeOffset.FromUnixTimeSeconds(dueData.Timestamp).ToLocalTime();
                DueDate = _dueDateTime.Value.ToString("dddd, dd MMMM yyyy, h:mm tt");
            }
        }

        private void ExtractServerFiles(AssignmentSubmissionDetails submission)
        {
            ServerFiles.Clear();

            if (submission.Plugins != null)
            {
                var filePlugin = submission.Plugins.FirstOrDefault(p => p.Type == "file");
                if (filePlugin?.FileAreas != null)
                    foreach (var area in filePlugin.FileAreas)
                    {
                        if (area.Files == null) continue;
                        foreach (var file in area.Files)
                            if (!string.IsNullOrWhiteSpace(file.FileName) && file.FileName != ".")
                                ServerFiles.Add(file);
                    }
            }

            OnPropertyChanged(nameof(HasServerFiles));
            OnPropertyChanged(nameof(HasAnyFiles));
        }

        private async Task LoadLiveStatusAsync()
        {
            var statusResponse = await _courseService.GetAssignmentStatusAsync(Assignment.Instance);

            if (statusResponse?.LastAttempt != null)
            {
                // Lock the UI if it's already graded
                IsSubmissionLocked = statusResponse.LastAttempt.GradingStatus == "graded";
                OnPropertyChanged(nameof(IsEditable));

                GradingStatus = statusResponse.LastAttempt.GradingStatus switch
                {
                    "graded" => "Graded",
                    "notgraded" => "Not graded",
                    _ => statusResponse.LastAttempt.GradingStatus
                };

                if (statusResponse.LastAttempt.Submission != null)
                {
                    var currentStatus = statusResponse.LastAttempt.Submission.Status;

                    SubmissionState = currentStatus switch
                    {
                        "new" => "No submissions have been made yet",
                        "draft" => "Draft (editable)",
                        "submitted" => "Submitted",
                        _ => currentStatus
                    };

                    SubmissionStatus = ServerFiles.Count > 0 ? "Files Saved to Server" : "No Files Uploaded";
                    CanSubmitFinal = !HasUnsavedChanges && HasServerFiles && currentStatus != "submitted";

                    if (statusResponse.LastAttempt.Submission.TimeModified > 0)
                        LastModified = DateTimeOffset
                            .FromUnixTimeSeconds(statusResponse.LastAttempt.Submission.TimeModified)
                            .ToLocalTime().ToString("dddd, dd MMMM yyyy, h:mm tt");

                    // Automatically load existing files into the workspace
                    ExtractServerFiles(statusResponse.LastAttempt.Submission);
                    CalculateTimeRemaining(currentStatus);

                    HasUnsavedChanges = false;
                }

                if (statusResponse?.Feedback != null)
                {
                    HasFeedback = true;
                    var rawGrade = !string.IsNullOrWhiteSpace(statusResponse.Feedback.GradeForDisplay)
                        ? statusResponse.Feedback.GradeForDisplay
                        : statusResponse.Feedback.Grade?.Grade ?? "No Grade Recorded";

                    FeedbackGrade = WebUtility.HtmlDecode(rawGrade);

                    if (statusResponse.Feedback.Grade?.TimeModified > 0)
                        FeedbackDate = DateTimeOffset.FromUnixTimeSeconds(statusResponse.Feedback.Grade.TimeModified)
                            .ToLocalTime().ToString("dddd, dd MMMM yyyy, h:mm tt");

                    ExtractFeedbackPlugins(statusResponse.Feedback);
                }
                else
                {
                    HasFeedback = false;
                }
            }
            else
            {
                SubmissionStatus = "Unable to load status.";
            }
        }

        private void ExtractFeedbackPlugins(AssignmentFeedback feedback)
        {
            FeedbackFiles.Clear();
            FeedbackComments = string.Empty;
            if (feedback.Plugins == null) return;

            var commentsPlugin = feedback.Plugins.FirstOrDefault(p => p.Type == "comments");
            var commentField = commentsPlugin?.EditorFields?.FirstOrDefault(e => e.Name == "comments");
            if (commentField != null) FeedbackComments = commentField.Text;

            var filePlugin = feedback.Plugins.FirstOrDefault(p => p.Type == "file");
            if (filePlugin?.FileAreas != null)
                foreach (var area in filePlugin.FileAreas)
                {
                    if (area.Files == null) continue;
                    foreach (var file in area.Files)
                        if (!string.IsNullOrWhiteSpace(file.FileName) && file.FileName != ".")
                            FeedbackFiles.Add(file);
                }
        }

        private void CalculateTimeRemaining(string? currentStatus)
        {
            if (!_dueDateTime.HasValue) return;

            var diff = _dueDateTime.Value - DateTimeOffset.Now;

            if (diff.TotalSeconds < 0)
                TimeRemaining = $"Assignment is overdue by {Math.Abs(diff.Days)} days {Math.Abs(diff.Hours)} hours";
            // Optional: Automatically lock submissions if overdue (depends on your university's Moodle config)
            // IsSubmissionLocked = true; 
            // OnPropertyChanged(nameof(IsEditable));
            else
                TimeRemaining = $"{diff.Days} days {diff.Hours} hours remaining";
        }

        // --- CONTINUOUS DRAFT WORKFLOW LOGIC ---

        public void AddStagedFile(string filePath)
        {
            if (!LocalStagedFiles.Any(f => f.FilePath == filePath))
            {
                LocalStagedFiles.Add(new LocalFileItem(filePath));
                HasUnsavedChanges = true;

                // Pipeline Rule: If you add new files, you MUST save changes 
                // before you are allowed to do the final Submit.
                CanSubmitFinal = false;

                OnPropertyChanged(nameof(HasStagedFiles));
                OnPropertyChanged(nameof(HasAnyFiles));
            }
        }

        public void RemoveStagedFile(LocalFileItem fileItem)
        {
            if (LocalStagedFiles.Contains(fileItem))
            {
                LocalStagedFiles.Remove(fileItem);
                HasUnsavedChanges = true;
                OnPropertyChanged(nameof(HasStagedFiles));
                OnPropertyChanged(nameof(HasAnyFiles));
            }
        }

        /// <summary>
        ///     Removes a file that is already saved on the Moodle server.
        /// </summary>
        public void RemoveServerFile(ModuleContent file)
        {
            if (ServerFiles.Contains(file))
            {
                ServerFiles.Remove(file);
                HasUnsavedChanges = true;

                // We set this to true so the "Save" button enables, 
                // even if no NEW local files were added.
                OnPropertyChanged(nameof(HasServerFiles));
                OnPropertyChanged(nameof(HasAnyFiles));

                // We must force the Submit button to False because Moodle 
                // won't let you "Final Submit" a draft that has pending deletions.
                CanSubmitFinal = false;
            }
        }

        /// <summary>
        ///     Uploads local files and saves the assignment state to Moodle.
        /// </summary>
        public async Task SubmitChangesAsync()
        {
            // If the assignment is already submitted, we should warn the user.
            if (SubmissionState.ToLower().Contains("submitted"))
                SubmissionStatus = "Notice: Cannot edit a 'Submitted' assignment. Revert to draft on Moodle first.";
            // return; // Uncomment this if you want to strictly prevent the API call
            IsSubmitting = true;
            SubmissionStatus = "Syncing changes with Moodle...";

            try
            {
                // Moodle's "files_filemanager" expects a draft item ID.
                // If we are deleting a file, we technically need to create a NEW draft area 
                // that contains only the files we want to keep.
                int? draftItemId = null;

                // 1. Upload new local files
                foreach (var fileItem in LocalStagedFiles)
                {
                    var uploadResult = await _courseService.UploadDraftFileAsync(fileItem.FilePath, draftItemId);
                    if (uploadResult != null && uploadResult.ItemId > 0) draftItemId = uploadResult.ItemId;
                }

                // 2. THE FIX: If the user removed server files and didn't add new ones, 
                // we still need to tell Moodle to update the file list.
                // We call Save with either the new draft ID or 0 if we want to CLEAR the assignment.
                bool success = await _courseService.SaveAssignmentSubmissionAsync(Assignment.Instance, draftItemId ?? 0);
        
                if (success)
                {
                    SubmissionStatus = "Draft Saved! You can now submit.";
                    LocalStagedFiles.Clear();
                    HasUnsavedChanges = false;
            
                    // Pipeline Rule: Now that changes are saved, unlock the Submit button
                    CanSubmitFinal = true; 
            
                    await LoadLiveStatusAsync(); 
                }
                else
                {
                    SubmissionStatus = "Moodle rejected the update (Assignment may be locked).";
                }
            }
            catch (Exception ex)
            {
                SubmissionStatus = $"Error: {ex.Message}";
            }
            finally
            {
                IsSubmitting = false;
            }
        }
        
        /// <summary>
        /// Phase 2: Finalizes the draft on Moodle, moving it to the "Submitted for grading" state.
        /// This locks the assignment and notifies the instructor.
        /// </summary>
        public async Task SubmitForGradingAsync()
        {
            // Safety check: Don't allow submission if there are unsaved local changes
            if (HasUnsavedChanges)
            {
                SubmissionStatus = "Please 'Save Changes' before final submission.";
                return;
            }

            IsSubmitting = true;
            SubmissionStatus = "Finalizing submission for grading...";

            try
            {
                // This calls the service method we added to your CourseService earlier
                bool success = await _courseService.SubmitAssignmentForGradingAsync(Assignment.Instance);
        
                if (success)
                {
                    SubmissionStatus = "Successfully Submitted for Grading!";
            
                    // Reload the status to switch the UI to the "Submitted (Read-Only)" view
                    await LoadLiveStatusAsync(); 
                }
                else
                {
                    SubmissionStatus = "Error: Moodle rejected the final submission.";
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

        public async void OpenSubmittedFile(ModuleContent file)
        {
            if (file == null || string.IsNullOrWhiteSpace(file.FileUrl)) return;
            var token = await _courseService.GetSavedTokenAsync();
            var separator = file.FileUrl.Contains('?') ? "&" : "?";
            var targetUrl = $"{file.FileUrl}{separator}token={token}";

            try
            {
                Process.Start(new ProcessStartInfo { FileName = targetUrl, UseShellExecute = true });
            }
            catch
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                    Process.Start("xdg-open", targetUrl);
            }
        }
    }
}

public class LocalFileItem
{
    public string FilePath { get; set; }

    // Automatically extracts just the file name (e.g., "document.pdf")
    public string FileName => Path.GetFileName(FilePath);

    public LocalFileItem(string filePath)
    {
        FilePath = filePath;
    }
}