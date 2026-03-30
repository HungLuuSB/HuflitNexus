using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Domain.Interfaces
{
    /// <summary>
    /// Defines the contract for fetching data from the external Moodle LMS.
    /// </summary>
    public interface IMoodleRepository
    {
        /// <summary>
        /// Retrieves the enrolled courses for the authenticated user based on timeline classification.
        /// </summary>
        /// <param name="token">The active Moodle web service token.</param>
        /// <param name="classification">The classification filter (e.g., 'inprogress', 'past', 'future'). Default is 'inprogress'.</param>
        /// <param name="limit">The number of courses to retrieve. Default is 0 (no limit).</param>
        /// <param name="offset">The offset for pagination. Default is 0.</param>
        /// <returns>The root response containing the array of courses.</returns>
        Task<TimelineClassificationResponse?> GetEnrolledCoursesAsync(string token, string classification = "inprogress", int limit = 0, int offset = 0);
        
        /// <summary>
        /// Retrieves the recent accessed enrolled courses for the authenticated user.
        /// </summary>
        /// <param name="token">The active Moodle web service token.</param>
        /// <param name="limit">The maximum number of courses to retrieve. Default is 3.</param>
        /// <returns>The root response containing the array of courses.</returns>
        Task<List<MoodleRecentCourse>> GetRecentCoursesAsync(string token, int limit = 3);

        /// <summary>
        /// Retrieves the site information for the authenticated user.
        /// </summary>
        /// <param name="token">The active Moodle web service token.</param>
        /// <returns>The root response containing the array of courses.</returns>
        Task<MoodleSiteInfo?> GetSiteInfoAsync(string token);

        /// <summary>
        /// Retrieves the hierarchical content structure of a specific course via the Moodle Web Service.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle Web Services token.</param>
        /// <param name="courseId">The unique identifier of the target course.</param>
        /// <returns>A list of CourseSection objects containing the modules, or an empty list if the request fails.</returns>
        /// <exception cref="ArgumentException">Thrown when the provided token is null or whitespace.</exception>
        Task<List<CourseSection>> GetCourseContentsAsync(string token, int courseId);

        /// <summary>
        /// Uploads a physical file to Moodle's temporary draft file area.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="filePath">The absolute local path to the file.</param>
        /// <param name="existingItemId">An optional draft item ID to append files to an existing draft area. Defaults to null.</param>
        /// <returns>The FileUploadResponse containing the draft itemid.</returns>
        /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
        Task<FileUploadResponse?> UploadDraftFileAsync(string token, string filePath, int? existingItemId = null);

        /// <summary>
        /// Submits the assignment using the uploaded draft item identifier.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="assignmentId">The unique identifier of the assignment instance.</param>
        /// <param name="draftItemId">The item identifier returned from the file upload process.</param>
        /// <returns>A boolean indicating success or failure.</returns>
        Task<bool> SaveAssignmentSubmissionAsync(string token, int assignmentId, int draftItemId);

        /// <summary>
        /// Retrieves the current submission and grading status for a specific assignment.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="assignId">The assignment ID.</param>
        /// <returns>The assignment status response.</returns>
        Task<AssignmentStatusResponse?> GetAssignmentStatusAsync(string token, int assignId);

        /// <summary>
        /// Gets the access information for a quiz, including if a password is required.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="quizId">The quiz ID.</param>
        /// <returns>The quiz access information.</returns>
        Task<QuizAccessInformation?> GetQuizAccessInfoAsync(string token, int quizId);

        /// <summary>
        /// Retrieves the user's past attempts for a specific quiz.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="quizId">The quiz ID.</param>
        /// <returns>The list of quiz attempts.</returns>
        Task<List<QuizAttempt>> GetUserAttemptsAsync(string token, int quizId);

        /// <summary>
        /// Starts a new quiz attempt, providing a password if required.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="quizId">The quiz ID.</param>
        /// <param name="password">The password for the quiz.</param>
        /// <returns>The quiz attempt.</returns>
        Task<QuizAttempt?> StartAttemptAsync(string token, int quizId, string password = "");

        /// <summary>
        /// Retrieves the raw JSON data for a specific page of an active quiz attempt.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="attemptId">The attempt ID.</param>
        /// <param name="page">The page number.</param>
        /// <returns>The raw attempt data.</returns>
        Task<string?> GetAttemptDataRawAsync(string token, int attemptId, int page);

        /// <summary>
        /// Submits quiz form data to Moodle. Used for both Autosaving (finish=0) and Final Submission (finish=1).
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="attemptId">The attempt ID.</param>
        /// <param name="formData">The form data.</param>
        /// <param name="finishAttempt">Whether to finish the attempt.</param>
        /// <returns>A boolean indicating success.</returns>
        Task<bool> ProcessAttemptAsync(string token, int attemptId, Dictionary<string, string> formData, bool finishAttempt);

        /// <summary>
        /// Pings the Moodle server to log that the user has viewed this course.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="courseId">The course ID.</param>
        /// <returns>A boolean indicating success.</returns>
        Task<bool> TriggerCourseViewAsync(string token, int courseId);
        
        /// <summary>
        /// Retrieves calendar events and deadlines from Moodle within a specific time range.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="timesortFrom">The start time sort unix timestamp.</param>
        /// <param name="limitnum">The maximum number of items.</param>
        /// <returns>The moodle calendar response.</returns>
        Task<MoodleCalendarResponse?> GetActionEventsByTimesortAsync(string token, long timesortFrom, int limitnum = 50);

        /// <summary>
        /// Retrieves all calendar events for the authenticated user.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <returns>The Moodle calendar events response.</returns>
        Task<MoodleCalendarEventsResponse?> GetCalendarEventsAsync(string token);

        /// <summary>
        /// Retrieves the recent conversations for the current user.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="userid">The authenticated user's id.</param>
        /// <returns>The conversations response.</returns>
        Task<MoodleConversationsResponse?> GetConversationsAsync(string token, int userid);

        /// <summary>
        /// Retrieves the messages for a specific conversation.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="userid">The authenticated user's id.</param>
        /// <param name="conversationId">The id of the conversation to fetch messages for.</param>
        /// <returns>The messages response.</returns>
        Task<MoodleMessagesResponse?> GetConversationMessagesAsync(string token, int userid, int conversationId);
        
        /// <summary>
        /// Sends an instant message to a specific conversation.
        /// </summary>
        /// <param name="token">The authenticated user's Moodle token.</param>
        /// <param name="conversationId">The conversation id.</param>
        /// <param name="text">The text of the message.</param>
        /// <returns>A boolean indicating success or failure.</returns>
        Task<bool> SendMessageAsync(string token, int conversationId, string text);
        
        /// <summary>
        /// Finalizes a draft submission, locking it for grading.
        /// </summary>
        Task<bool> SubmitForGradingAsync(string token, int assignmentId);
    }
}