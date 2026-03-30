using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Domain.Interfaces;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Infrastructure.Networking
{
    /// <summary>
    /// Concrete implementation of the Moodle repository using HttpClient for REST API communication.
    /// </summary>
    public class MoodleRepository : IMoodleRepository
    {
        private readonly HttpClient _httpClient;
        private const string BaseApiUrl = "https://courses.huflit.edu.vn/webservice/rest/server.php";
        private const string UploadApiUrl = "https://courses.huflit.edu.vn/webservice/upload.php";

        /// <summary>
        /// Initializes a new instance of the <see cref="MoodleRepository"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client.</param>
        public MoodleRepository(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        /// <inheritdoc/>
        public async Task<TimelineClassificationResponse?> GetEnrolledCoursesAsync(
            string token, string classification = "inprogress", int limit = 9, int offset = 0)
        {
            // Added &sort=fullname to ensure the items stay in the same order across pages
            string url = $"{BaseApiUrl}?wstoken={token}" +
                         $"&wsfunction=core_course_get_enrolled_courses_by_timeline_classification" +
                         $"&classification={classification}" +
                         $"&limit={limit}" +
                         $"&offset={offset}" +
                         $"&sort=fullname" + 
                         $"&moodlewsrestformat=json";

            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<TimelineClassificationResponse>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[APP LOG] Moodle API Error: {ex.Message}");
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<List<MoodleRecentCourse>> GetRecentCoursesAsync(string token, int limit = 3)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return new List<MoodleRecentCourse>();
            }

            Console.WriteLine($"[APP LOG] MODULE: MoodleRepository | ACTION: Fetching {limit} Recent Courses | STATUS: EXECUTING");

            // wsfunction=core_course_get_recent_courses
            string requestUrl = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_course_get_recent_courses&limit={limit}&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {requestUrl}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(requestUrl);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (jsonResponse.Contains("\"exception\""))
                {
                    Console.WriteLine("[APP LOG] MODULE: MoodleRepository | ACTION: Moodle API Exception | STATUS: FAILED");
                    return new List<MoodleRecentCourse>();
                }

                List<MoodleRecentCourse>? result = JsonSerializer.Deserialize<List<MoodleRecentCourse>>(jsonResponse);
                
                Console.WriteLine($"[APP LOG] MODULE: MoodleRepository | ACTION: Recent Courses Parsed | STATUS: SUCCESS | COUNT: {result?.Count ?? 0}");
                return result ?? new List<MoodleRecentCourse>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[APP LOG] MODULE: MoodleRepository | ACTION: Fetch Recent Failed | STATUS: FAILED | ERROR: {ex.Message}");
                return new List<MoodleRecentCourse>();
            }
        }
        
        /// <inheritdoc/>
        public async Task<MoodleSiteInfo?> GetSiteInfoAsync(string token)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_webservice_get_site_info&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<MoodleSiteInfo>(json);
            }
            catch { return null; }
        }
        
        /// <inheritdoc/>
        public async Task<List<CourseSection>> GetCourseContentsAsync(string token, int courseId)
        {
            // The specific Moodle Web Service function for course modules
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_course_get_contents&courseid={courseId}&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");

            try
            {
                Console.WriteLine($"[APP LOG] API CALL -> Fetching Contents for Course ID: {courseId}");
        
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode(); // Throws if not 200 OK
        
                string json = await response.Content.ReadAsStringAsync();
        
                // Deserialize and return. If null, return an empty list.
                return JsonSerializer.Deserialize<List<CourseSection>>(json) ?? new List<CourseSection>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[APP LOG] Moodle API Error (GetCourseContents): {ex.Message}");
                return new List<CourseSection>();
            }
        }
        
        /// <inheritdoc/>
        public async Task<FileUploadResponse?> UploadDraftFileAsync(string token, string filePath, int? existingItemId = null)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The target file for upload could not be located.", filePath);
            }

            // CRITICAL FIX 1: Use upload.php and the parameter 'token' instead of 'wstoken'
            string url = $"{UploadApiUrl}?token={token}";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            string fileName = Path.GetFileName(filePath);

            using var form = new MultipartFormDataContent();
            
            // Set the draft area parameters
            // CRITICAL UPDATE: Pass the existing item ID to append files, or "0" to create a new draft area
            string itemIdValue = existingItemId?.ToString() ?? "0";
            form.Add(new StringContent(itemIdValue), "itemid");
            form.Add(new StringContent("user"), "component");
            form.Add(new StringContent("draft"), "filearea");

            // Attach the binary payload
            byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
            var fileContent = new ByteArrayContent(fileBytes);
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
            
            // The name "file" is required by Moodle's upload handler
            form.Add(fileContent, "file", fileName);

            try
            {
                Console.WriteLine($"[INFO] MoodleRepository: Executing multipart upload to {UploadApiUrl}");
                
                HttpResponseMessage response = await _httpClient.PostAsync(url, form);
                response.EnsureSuccessStatusCode();
                
                string json = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[DEBUG] MoodleRepository Upload Response: {json}");
                
                // CRITICAL FIX 2: upload.php returns a JSON Array of results, not a single object.
                List<FileUploadResponse>? results = JsonSerializer.Deserialize<List<FileUploadResponse>>(json);
                
                // Return the first successfully uploaded file instance
                return results?.FirstOrDefault();
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Upload JSON Parsing failed. Details: {jsonEx.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: File upload network failure. Details: {ex.Message}");
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<bool> SaveAssignmentSubmissionAsync(string token, int assignmentId, int draftItemId)
        {
            // Note: Moodle requires URL-encoded form data for complex plugin data payloads.
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=mod_assign_save_submission&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");

            var values = new Dictionary<string, string>
            {
                { "assignmentid", assignmentId.ToString() },
                { "plugindata[files_filemanager]", draftItemId.ToString() }
            };

            using var content = new FormUrlEncodedContent(values);

            try
            {
                Console.WriteLine($"[INFO] MoodleRepository: Saving submission for assignment ID {assignmentId}.");
                HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                
                // Moodle typically returns an empty array or null on successful submission
                return true; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Submission failed. Details: {ex.Message}");
                return false;
            }
        }
        
        /// <inheritdoc/>
        public async Task<AssignmentStatusResponse?> GetAssignmentStatusAsync(string token, int assignId)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=mod_assign_get_submission_status&assignid={assignId}&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                
                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<AssignmentStatusResponse>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Failed to fetch assignment status. {ex.Message}");
                return null;
            }
        }
        
        /// <inheritdoc/>
        public async Task<QuizAccessInformation?> GetQuizAccessInfoAsync(string token, int quizId)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=mod_quiz_get_quiz_access_information&quizid={quizId}&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                return JsonSerializer.Deserialize<QuizAccessInformation>(await response.Content.ReadAsStringAsync());
            }
            catch { return null; }
        }

        /// <inheritdoc/>
        public async Task<List<QuizAttempt>> GetUserAttemptsAsync(string token, int quizId)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=mod_quiz_get_user_attempts&quizid={quizId}&status=all&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                QuizAttemptsResponse? result = JsonSerializer.Deserialize<QuizAttemptsResponse>(await response.Content.ReadAsStringAsync());
                return result?.Attempts ?? new List<QuizAttempt>();
            }
            catch { return new List<QuizAttempt>(); }
        }

        /// <inheritdoc/>
        public async Task<QuizAttempt?> StartAttemptAsync(string token, int quizId, string password = "")
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=mod_quiz_start_attempt&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            
            var values = new Dictionary<string, string> { { "quizid", quizId.ToString() } };
            
            if (!string.IsNullOrWhiteSpace(password))
            {
                values.Add("preflightdata[quizpassword]", password);
            }

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(url, new FormUrlEncodedContent(values));
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                
                // If the password was wrong, Moodle throws a JSON error here. 
                // A robust implementation should check for the "errorcode" property before deserializing.
                
                // Moodle returns the attempt wrapped in an "attempt" object
                using var document = JsonDocument.Parse(json);
                if (document.RootElement.TryGetProperty("attempt", out JsonElement attemptElement))
                {
                    return JsonSerializer.Deserialize<QuizAttempt>(attemptElement.GetRawText());
                }
                return null;
            }
            catch { return null; }
        }
        
        /// <inheritdoc/>
        public async Task<string?> GetAttemptDataRawAsync(string token, int attemptId, int page)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=mod_quiz_get_attempt_data&attemptid={attemptId}&page={page}&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch { return null; }
        }

        /// <inheritdoc/>
        public async Task<bool> ProcessAttemptAsync(string token, int attemptId, Dictionary<string, string> formData, bool finishAttempt)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=mod_quiz_process_attempt&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            
            var values = new Dictionary<string, string>
            {
                { "attemptid", attemptId.ToString() },
                { "finishattempt", finishAttempt ? "1" : "0" }
            };

            // Moodle API expects arrays formatted as data[0][name]=key & data[0][value]=val
            int i = 0;
            foreach (var kvp in formData)
            {
                values.Add($"data[{i}][name]", kvp.Key);
                values.Add($"data[{i}][value]", kvp.Value);
                i++;
            }

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(url, new FormUrlEncodedContent(values));
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch { return false; }
        }
        
        /// <inheritdoc/>
        public async Task<bool> TriggerCourseViewAsync(string token, int courseId)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_course_view_course&courseid={courseId}&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");
            try
            {
                // Moodle simply returns null or a status boolean if successful
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch 
            { 
                return false; 
            }
        }
        
        /// <inheritdoc />
        public async Task<MoodleCalendarResponse?> GetActionEventsByTimesortAsync(string token, long timesortFrom, int limitnum = 50)
        {
            // Build the URL using the 'token' parameter passed into the method
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_calendar_get_action_events_by_timesort" +
                         $"&moodlewsrestformat=json&timesortfrom={timesortFrom}&limitnum={limitnum}";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
        
                // Use JsonSerializer (System.Text.Json) instead of JsonConvert (Newtonsoft)
                return JsonSerializer.Deserialize<MoodleCalendarResponse>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Calendar fetch failed. {ex.Message}");
                return null;
            }
        }

        /// <inheritdoc />
        public async Task<MoodleCalendarEventsResponse?> GetCalendarEventsAsync(string token)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_calendar_get_calendar_events&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
        
                return JsonSerializer.Deserialize<MoodleCalendarEventsResponse>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Calendar events fetch failed. {ex.Message}");
                return null;
            }
        }

        /// <inheritdoc />
        public async Task<MoodleConversationsResponse?> GetConversationsAsync(string token, int userid)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_message_get_conversations&userid={userid}&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
        
                return JsonSerializer.Deserialize<MoodleConversationsResponse>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Get conversations failed. {ex.Message}");
                return null;
            }
        }

        /// <inheritdoc />
        public async Task<MoodleMessagesResponse?> GetConversationMessagesAsync(string token, int userid, int conversationId)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_message_get_conversation_messages&currentuserid={userid}&convid={conversationId}&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
        
                return JsonSerializer.Deserialize<MoodleMessagesResponse>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Get messages failed. {ex.Message}");
                return null;
            }
        }

        /// <inheritdoc />
        public async Task<bool> SendMessageAsync(string token, int conversationId, string text)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=core_message_send_messages_to_conversation&moodlewsrestformat=json";
            Console.WriteLine($"[APP LOG] Moodle API URL: {url}");

            var values = new Dictionary<string, string>
            {
                { "conversationid", conversationId.ToString() },
                { "messages[0][text]", text },
                { "messages[0][textformat]", "1" }
            };

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(url, new FormUrlEncodedContent(values));
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Send message failed. {ex.Message}");
                return false;
            }
        }
        
        public async Task<bool> SubmitForGradingAsync(string token, int assignmentId)
        {
            string url = $"{BaseApiUrl}?wstoken={token}&wsfunction=mod_assign_submit_for_grading&moodlewsrestformat=json";
    
            var values = new Dictionary<string, string>
            {
                { "assignmentid", assignmentId.ToString() },
                { "acceptsubmissionstatement", "1" } // Required by most university Moodle instances
            };

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(url, new FormUrlEncodedContent(values));
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] MoodleRepository: Final submit failed. {ex.Message}");
                return false;
            }
        }
    }
}