using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    public class QuizAccessInformation
    {
        [JsonPropertyName("ispreflightcheckrequired")]
        public bool IsPasswordRequired { get; set; }

        [JsonPropertyName("preventaccessreasons")]
        public List<string>? PreventAccessReasons { get; set; }
    }

    public class QuizAttempt
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("quiz")]
        public int QuizId { get; set; }

        [JsonPropertyName("attempt")]
        public int AttemptNumber { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; } = string.Empty; // "inprogress", "finished", "abandoned"

        [JsonPropertyName("timefinish")]
        public long TimeFinish { get; set; }
        
        [JsonPropertyName("timestart")]
        public long TimeStart { get; set; }

        [JsonPropertyName("sumgrades")]
        public double? SumGrades { get; set; }
        
        [JsonPropertyName("currentpage")]
        public int CurrentPage { get; set; }
    }

    public class QuizAttemptsResponse
    {
        [JsonPropertyName("attempts")]
        public List<QuizAttempt>? Attempts { get; set; }
    }
}