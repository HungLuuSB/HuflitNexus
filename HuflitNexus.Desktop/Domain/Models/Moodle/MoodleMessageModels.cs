using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    public class MoodleConversationsResponse
    {
        [JsonPropertyName("conversations")]
        public List<MoodleConversation> Conversations { get; set; } = new();
    }

    public class MoodleConversation
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("subname")]
        public string? Subname { get; set; }

        [JsonPropertyName("imageurl")]
        public string? ImageUrl { get; set; }

        [JsonPropertyName("type")]
        public int Type { get; set; }

        [JsonPropertyName("membercount")]
        public int MemberCount { get; set; }

        [JsonPropertyName("isread")]
        public bool IsRead { get; set; }

        [JsonPropertyName("unreadcount")]
        public int? UnreadCount { get; set; }

        [JsonPropertyName("members")]
        public List<MoodleConversationMember> Members { get; set; } = new();

        [JsonPropertyName("messages")]
        public List<MoodleMessage> Messages { get; set; } = new();

        [JsonPropertyName("candeletemessagesforallusers")]
        public bool CanDeleteMessagesForAllUsers { get; set; }
    }

    public class MoodleConversationMember
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("fullname")]
        public string Fullname { get; set; } = string.Empty;

        [JsonPropertyName("profileimageurl")]
        public string ProfileImageUrl { get; set; } = string.Empty;

        [JsonPropertyName("profileimageurlsmall")]
        public string ProfileImageUrlSmall { get; set; } = string.Empty;

        [JsonPropertyName("isonline")]
        public bool? IsOnline { get; set; }

        [JsonPropertyName("showonlinestatus")]
        public bool ShowOnlineStatus { get; set; }

        [JsonPropertyName("isblocked")]
        public bool IsBlocked { get; set; }

        [JsonPropertyName("iscontact")]
        public bool IsContact { get; set; }

        [JsonPropertyName("isdeleted")]
        public bool IsDeleted { get; set; }

        [JsonPropertyName("requirescontact")]
        public bool? RequiresContact { get; set; }

        [JsonPropertyName("canmessage")]
        public bool? CanMessage { get; set; }

        [JsonPropertyName("canmessageevenifblocked")]
        public bool? CanMessageEvenIfBlocked { get; set; }

        [JsonPropertyName("contactrequests")]
        public List<object> ContactRequests { get; set; } = new();
    }

    public class MoodleMessagesResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("members")]
        public List<MoodleConversationMember> Members { get; set; } = new();

        [JsonPropertyName("messages")]
        public List<MoodleMessage> Messages { get; set; } = new();
    }

    public class MoodleMessage
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("useridfrom")]
        public int UserIdFrom { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("timecreated")]
        public long TimeCreated { get; set; }
    }
}