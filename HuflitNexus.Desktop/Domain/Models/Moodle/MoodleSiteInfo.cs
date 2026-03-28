using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    public class MoodleSiteInfo
    {
        [JsonPropertyName("sitename")]
        public string SiteName { get; set; } = string.Empty;

        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("firstname")]
        public string Firstname { get; set; } = string.Empty;

        [JsonPropertyName("lastname")]
        public string Lastname { get; set; } = string.Empty;

        [JsonPropertyName("fullname")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("lang")]
        public string Lang { get; set; } = string.Empty;

        [JsonPropertyName("userid")]
        public int UserId { get; set; }

        [JsonPropertyName("siteurl")]
        public string SiteUrl { get; set; } = string.Empty;

        [JsonPropertyName("userpictureurl")]
        public string UserPictureUrl { get; set; } = string.Empty;

        [JsonPropertyName("functions")]
        public List<MoodleFunction> Functions { get; set; } = new();

        [JsonPropertyName("downloadfiles")]
        public int DownloadFiles { get; set; }

        [JsonPropertyName("uploadfiles")]
        public int UploadFiles { get; set; }

        [JsonPropertyName("release")]
        public string Release { get; set; } = string.Empty;

        [JsonPropertyName("version")]
        public string Version { get; set; } = string.Empty;

        [JsonPropertyName("mobilecssurl")]
        public string MobileCssUrl { get; set; } = string.Empty;

        [JsonPropertyName("advancedfeatures")]
        public List<AdvancedFeature> AdvancedFeatures { get; set; } = new();

        [JsonPropertyName("usercanmanageownfiles")]
        public bool UserCanManageOwnFiles { get; set; }

        [JsonPropertyName("userquota")]
        public long UserQuota { get; set; }

        [JsonPropertyName("usermaxuploadfilesize")]
        public long UserMaxUploadFileSize { get; set; }

        [JsonPropertyName("userhomepage")]
        public int UserHomepage { get; set; }

        [JsonPropertyName("userprivateaccesskey")]
        public string UserPrivateAccessKey { get; set; } = string.Empty;

        [JsonPropertyName("siteid")]
        public int SiteId { get; set; }

        [JsonPropertyName("sitecalendartype")]
        public string SiteCalendarType { get; set; } = string.Empty;

        [JsonPropertyName("usercalendartype")]
        public string UserCalendarType { get; set; } = string.Empty;

        [JsonPropertyName("userissiteadmin")]
        public bool UserIsSiteAdmin { get; set; }

        [JsonPropertyName("theme")]
        public string Theme { get; set; } = string.Empty;

        [JsonPropertyName("limitconcurrentlogins")]
        public int LimitConcurrentLogins { get; set; }

        [JsonPropertyName("usersessionscount")]
        public int UserSessionsCount { get; set; }

        [JsonPropertyName("policyagreed")]
        public int PolicyAgreed { get; set; }
    }

    public class MoodleFunction
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("version")]
        public string Version { get; set; } = string.Empty;
    }

    public class AdvancedFeature
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public int Value { get; set; }
    }
}