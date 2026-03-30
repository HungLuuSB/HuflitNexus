using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Core.Security;
using HuflitNexus.Desktop.Domain.Interfaces;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Application.Services
{
    /// <summary>
    /// Orchestrates course-related business logic, connecting secure storage with the external repository.
    /// </summary>
    public class CourseService
    {
        private readonly IMoodleRepository _moodleRepository;
        private readonly SecureStorageService _secureStorage;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseService"/> class.
        /// </summary>
        /// <param name="moodleRepository">The moodle repository.</param>
        /// <param name="secureStorage">The secure storage service.</param>
        public CourseService(IMoodleRepository moodleRepository, SecureStorageService secureStorage)
        {
            _moodleRepository = moodleRepository ?? throw new ArgumentNullException(nameof(moodleRepository));
            _secureStorage = secureStorage ?? throw new ArgumentNullException(nameof(secureStorage));
        }

        /// <summary>
        /// Retrieves the user's active courses by automatically fetching the stored token.
        /// </summary>
        /// <returns>A list of Moodle courses, or an empty list if authentication fails or no courses are found.</returns>
        public async Task<List<MoodleCourse>> GetActiveCoursesAsync()
        {
            Console.WriteLine("[APP LOG] MODULE: CourseService | ACTION: Initiating Active Courses Fetch | STATUS: EXECUTING");

            MoodleAuthData? authData = await _secureStorage.LoadTokenAsync();

            if (authData == null || string.IsNullOrWhiteSpace(authData.Token))
            {
                Console.WriteLine("[APP LOG] MODULE: CourseService | ACTION: Token validation | STATUS: FAILED");
                return new List<MoodleCourse>();
            }

            TimelineClassificationResponse? response = await _moodleRepository.GetEnrolledCoursesAsync(authData.Token);

            if (response == null || response.Courses == null)
            {
                Console.WriteLine("[APP LOG] MODULE: CourseService | ACTION: Course retrieval | STATUS: FAILED");
                return new List<MoodleCourse>();
            }

            Console.WriteLine($"[APP LOG] MODULE: CourseService | ACTION: Course retrieval | STATUS: SUCCESS | COUNT: {response.Courses.Count}");
            return response.Courses;
        }
        
        /// <summary>
        /// Orchestrates the retrieval of recently accessed courses by fetching the stored token automatically.
        /// </summary>
        /// <param name="limit">The number of items to return.</param>
        /// <returns>A list of recent courses.</returns>
        public async Task<List<MoodleRecentCourse>> GetRecentCoursesAsync(int limit = 3)
        {
            MoodleAuthData? authData = await _secureStorage.LoadTokenAsync();

            if (authData == null || string.IsNullOrWhiteSpace(authData.Token))
            {
                return new List<MoodleRecentCourse>();
            }

            return await _moodleRepository.GetRecentCoursesAsync(authData.Token, limit);
        }
        
        /// <summary>
        /// Fetches courses based on classification (past, inprogress, future) with pagination support.
        /// </summary>
        /// <param name="classification">The classification to fetch for.</param>
        /// <param name="limit">The maximum number of courses to return.</param>
        /// <param name="offset">The current offset of results.</param>
        /// <returns>A timeline classification response.</returns>
        public async Task<TimelineClassificationResponse?> GetTimelineCoursesAsync(
            string classification, int limit, int offset)
        {
            var authData = await _secureStorage.LoadTokenAsync();
            if (authData == null || string.IsNullOrWhiteSpace(authData.Token)) 
            {
                return null;
            }

            return await _moodleRepository.GetEnrolledCoursesAsync(
                authData.Token, classification, limit, offset);
        }
        
        /// <summary>
        /// Fetches the modules of a course.
        /// </summary>
        /// <param name="courseId">The ID of the course.</param>
        /// <returns>A list of course sections.</returns>
        public async Task<List<CourseSection>> GetCourseContentAsync(int courseId)
        {
            var authData = await _secureStorage.LoadTokenAsync();
            if (authData == null || string.IsNullOrWhiteSpace(authData.Token)) 
            {
                return new List<CourseSection>();
            }

            return await _moodleRepository.GetCourseContentsAsync(
                authData.Token, courseId);
        }
        
        /// <summary>
        /// Fetches the user Token.
        /// </summary>
        /// <returns>The stored user token, or an empty string if not found.</returns>
        public async Task<string> GetSavedTokenAsync()
        {
            var authData = await _secureStorage.LoadTokenAsync();
            if (authData == null || string.IsNullOrWhiteSpace(authData.Token)) 
            {
                return string.Empty;
            }

            return authData.Token;
        }
        
        /// <summary>
        /// Uploads a draft file to Moodle for assignment submission. 
        /// If adding multiple files to the same submission, pass the existing draft ItemId.
        /// </summary>
        public async Task<FileUploadResponse?> UploadDraftFileAsync(string filePath, int? existingItemId = null)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) return null;
    
            // NOTE: You will need to update your _moodleRepository.UploadDraftFileAsync 
            // to accept and pass the 'itemid' parameter to Moodle's core_files_upload WS if existingItemId has a value.
            return await _moodleRepository.UploadDraftFileAsync(token, filePath, existingItemId);
        }

        /// <summary>
        /// Links an uploaded draft file to a specific assignment instance.
        /// </summary>
        /// <param name="assignmentInstanceId">The assignment ID.</param>
        /// <param name="draftItemId">The item ID of the draft file.</param>
        /// <returns>A boolean indicating success.</returns>
        public async Task<bool> SaveAssignmentSubmissionAsync(int assignmentInstanceId, int draftItemId)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) 
            {
                return false;
            }
            return await _moodleRepository.SaveAssignmentSubmissionAsync(token, assignmentInstanceId, draftItemId);
        }
        
        /// <summary>
        /// Fetch submission status for an assignment instance.
        /// </summary>
        /// <param name="assignmentInstanceId">The assignment ID.</param>
        /// <returns>The assignment status response.</returns>
        public async Task<AssignmentStatusResponse?> GetAssignmentStatusAsync(int assignmentInstanceId)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) 
            {
                return null;
            }
            return await _moodleRepository.GetAssignmentStatusAsync(token, assignmentInstanceId);
        }
        
        /// <summary>
        /// Gets the access information for a quiz, including if a password is required.
        /// </summary>
        /// <param name="quizId">The quiz ID.</param>
        /// <returns>Quiz access information.</returns>
        public async Task<QuizAccessInformation?> GetQuizAccessInfoAsync(int quizId)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) 
            {
                return null;
            }
            return await _moodleRepository.GetQuizAccessInfoAsync(token, quizId);
        }

        /// <summary>
        /// Retrieves the user's past attempts for a specific quiz.
        /// </summary>
        /// <param name="quizId">The quiz ID.</param>
        /// <returns>A list of quiz attempts.</returns>
        public async Task<List<QuizAttempt>> GetUserAttemptsAsync(int quizId)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) 
            {
                return new List<QuizAttempt>();
            }
            return await _moodleRepository.GetUserAttemptsAsync(token, quizId);
        }

        /// <summary>
        /// Starts a new quiz attempt, providing a password if required.
        /// </summary>
        /// <param name="quizId">The quiz ID.</param>
        /// <param name="password">The password for the quiz.</param>
        /// <returns>The quiz attempt.</returns>
        public async Task<QuizAttempt?> StartAttemptAsync(int quizId, string password = "")
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) 
            {
                return null;
            }
            return await _moodleRepository.StartAttemptAsync(token, quizId, password);
        }
        
        /// <summary>
        /// Retrieves the raw JSON data for a specific page of an active quiz attempt.
        /// </summary>
        /// <param name="attemptId">The attempt ID.</param>
        /// <param name="page">The page number.</param>
        /// <returns>The raw attempt data string.</returns>
        public async Task<string?> GetAttemptDataRawAsync(int attemptId, int page)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) 
            {
                return null;
            }
            return await _moodleRepository.GetAttemptDataRawAsync(token, attemptId, page);
        }

        /// <summary>
        /// Submits quiz form data to Moodle. Used for both Autosaving (finish=0) and Final Submission (finish=1).
        /// </summary>
        /// <param name="attemptId">The attempt ID.</param>
        /// <param name="formData">The form data.</param>
        /// <param name="finishAttempt">Whether to finish the attempt.</param>
        /// <returns>A boolean indicating success.</returns>
        public async Task<bool> ProcessAttemptAsync(int attemptId, Dictionary<string, string> formData, bool finishAttempt)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) 
            {
                return false;
            }
            return await _moodleRepository.ProcessAttemptAsync(token, attemptId, formData, finishAttempt);
        }
        
        /// <summary>
        /// Pings the Moodle server to log that the user has viewed this course.
        /// </summary>
        /// <param name="courseId">The course ID.</param>
        /// <returns>A boolean indicating success.</returns>
        public async Task<bool> TriggerCourseViewAsync(int courseId)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) 
            {
                return false;
            }
            return await _moodleRepository.TriggerCourseViewAsync(token, courseId);
        }

        /// <summary>
        /// Retrieves calendar events and deadlines from Moodle within a specific time range.
        /// </summary>
        /// <param name="timesortFrom">The start time sort unix timestamp.</param>
        /// <param name="limitnum">The maximum number of items.</param>
        /// <returns>The moodle calendar response.</returns>
        public async Task<MoodleCalendarResponse?> GetActionEventsByTimesortAsync(long timesortFrom, int limitnum = 50)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }
            return await _moodleRepository.GetActionEventsByTimesortAsync(token, timesortFrom, limitnum);
        }
        
        /// <summary>
        /// Fetches all upcoming deadlines from the Moodle calendar.
        /// </summary>
        /// <returns>A collection of domain-mapped CalendarEvents.</returns>
        public async Task<IEnumerable<CalendarEvent>> GetAllDeadlinesAsync()
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) return Enumerable.Empty<CalendarEvent>();

            MoodleCalendarEventsResponse? rawResponse = await _moodleRepository.GetCalendarEventsAsync(token);

            if (rawResponse?.Events == null) return Enumerable.Empty<CalendarEvent>();

            return rawResponse.Events.Select(e => new CalendarEvent
            {
                Name = e.Name,
                Description = e.Description,
                DueDate = DateTimeOffset.FromUnixTimeSeconds(e.TimeStart).LocalDateTime,
                CourseName = e.CourseId.ToString(), // Or map to a real name if needed
                EventType = e.ModuleName
            });
        }
        
        public async Task<bool> SubmitAssignmentForGradingAsync(int assignmentId)
        {
            string token = await GetSavedTokenAsync();
            if (string.IsNullOrEmpty(token)) return false;
            return await _moodleRepository.SubmitForGradingAsync(token, assignmentId);
        }
    }
}