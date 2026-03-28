using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;
using HuflitNexus.Desktop.Infrastructure.Networking;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class ActiveQuizViewModel : ViewModelBase
    {
        private readonly CourseService _courseService;
        private readonly CourseModule _quizModule;
        private readonly QuizAttempt _activeAttempt;

        private int _currentPageIndex = 0;
        private int _nextPageIndex = -1;
        private bool _isLoading = true;
        private string _syncStatus = "All changes saved";

        public ObservableCollection<ParsedQuestion> Questions { get; } = new();

        public string QuizName => _quizModule.Name;
        public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }
        public string SyncStatus { get => _syncStatus; set => SetProperty(ref _syncStatus, value); }
        public bool CanGoNext => _nextPageIndex != -1;

        public ActiveQuizViewModel(QuizAttempt attempt, CourseModule module, CourseService courseService)
        {
            _activeAttempt = attempt ?? throw new ArgumentNullException(nameof(attempt));
            _quizModule = module ?? throw new ArgumentNullException(nameof(module));
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));

            _ = LoadPageAsync(_activeAttempt.CurrentPage);
        }

        private async Task LoadPageAsync(int pageNumber)
        {
            IsLoading = true;
            Questions.Clear();

            string? rawJson = await _courseService.GetAttemptDataRawAsync(_activeAttempt.Id, pageNumber);
            if (rawJson != null)
            {
                using var document = JsonDocument.Parse(rawJson);
                var root = document.RootElement;

                // Determine if there is a next page (-1 means this is the last page)
                _nextPageIndex = root.GetProperty("nextpage").GetInt32();
                OnPropertyChanged(nameof(CanGoNext));

                // Extract and parse the questions
                if (root.TryGetProperty("questions", out var questionsArray))
                {
                    foreach (var qElement in questionsArray.EnumerateArray())
                    {
                        int slot = qElement.GetProperty("slot").GetInt32();
                        int qNum = int.Parse(qElement.GetProperty("questionnumber").GetString() ?? "0");
                        string type = qElement.GetProperty("type").GetString() ?? "unknown";
                        string html = qElement.GetProperty("html").GetString() ?? "";

                        // Call our HtmlAgilityPack Parser!
                        var parsedQuestion = MoodleHtmlParser.ParseQuestionHtml(html, slot, qNum, type);
                        Questions.Add(parsedQuestion);
                    }
                }
            }
            IsLoading = false;
        }

        /// <summary>
        /// Triggered directly by the UI when a user clicks a RadioButton/CheckBox.
        /// </summary>
        public async void SelectOptionCommand(ParsedOption selectedOption)
        {
            // Update UI state to ensure radio grouping acts correctly
            foreach (var opt in selectedOption.ParentQuestion.Options)
            {
                opt.IsChecked = (opt == selectedOption);
                OnPropertyChanged(nameof(opt.IsChecked)); // Force UI refresh
            }

            SyncStatus = "Saving...";

            // Prepare the payload (The answer + The security tokens)
            var payload = new Dictionary<string, string>
            {
                { selectedOption.InputName, selectedOption.Value }
            };

            foreach (var hidden in selectedOption.ParentQuestion.HiddenInputs)
            {
                payload.Add(hidden.Key, hidden.Value);
            }

            // Execute the Autosave
            bool success = await _courseService.ProcessAttemptAsync(_activeAttempt.Id, payload, false);
            
            SyncStatus = success ? "All changes saved" : "Failed to save (Offline)";
        }
    }
}