using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class UserProfileViewModel : ViewModelBase
    {
        private readonly UserService _userService;
        private bool _isLoading;
        private string _userFullName = string.Empty;
        private string _userEmail = string.Empty;
        private string _userId = string.Empty;
        private Bitmap? _profileBitmap;
        private string _siteName = string.Empty;
        private string _language = string.Empty;
        private string _moodleRelease = string.Empty;
        private string _theme = string.Empty;
        private string _userQuota = string.Empty;
        private string _maxUploadSize = string.Empty;
        private string _isSiteAdmin = string.Empty;
        private string _sessionCount = string.Empty;

        public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }
        public string UserFullName { get => _userFullName; set => SetProperty(ref _userFullName, value); }
        public string UserEmail { get => _userEmail; set => SetProperty(ref _userEmail, value); }
        public string UserId { get => _userId; set => SetProperty(ref _userId, value); }
        public Bitmap? ProfileBitmap { get => _profileBitmap; set => SetProperty(ref _profileBitmap, value); }
        public string SiteName { get => _siteName; set => SetProperty(ref _siteName, value); }
        public string Language { get => _language; set => SetProperty(ref _language, value); }
        public string MoodleRelease { get => _moodleRelease; set => SetProperty(ref _moodleRelease, value); }
        public string Theme { get => _theme; set => SetProperty(ref _theme, value); }
        public string UserQuota { get => _userQuota; set => SetProperty(ref _userQuota, value); }
        public string MaxUploadSize { get => _maxUploadSize; set => SetProperty(ref _maxUploadSize, value); }
        public string IsSiteAdmin { get => _isSiteAdmin; set => SetProperty(ref _isSiteAdmin, value); }
        public string SessionCount { get => _sessionCount; set => SetProperty(ref _sessionCount, value); }

        public UserProfileViewModel(UserService userService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        public async Task LoadAsync()
        {
            if (IsLoading) return;

            IsLoading = true;

            try
            {
                MoodleSiteInfo? profile = await _userService.GetUserProfileAsync();

                if (profile != null)
                {
                    UserFullName = profile.FullName;
                    UserId = profile.UserId.ToString();
                    UserEmail = profile.Username;
                    SiteName = profile.SiteName;
                    Language = new CultureInfo(profile.Lang).DisplayName;
                    MoodleRelease = profile.Release;
                    Theme = profile.Theme;
                    UserQuota = FormatBytes(profile.UserQuota);
                    MaxUploadSize = FormatBytes(profile.UserMaxUploadFileSize);
                    IsSiteAdmin = profile.UserIsSiteAdmin ? "Yes" : "No";
                    SessionCount = profile.UserSessionsCount.ToString();

                    if (!string.IsNullOrEmpty(profile.UserPictureUrl))
                    {
                        using var httpClient = new HttpClient();
                        var bytes = await httpClient.GetByteArrayAsync(profile.UserPictureUrl);
                        using var stream = new MemoryStream(bytes);
                        ProfileBitmap = new Bitmap(stream);
                    }
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private static string FormatBytes(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
            int i = 0;
            double dblSByte = bytes;
            while (dblSByte >= 1024 && i < suffixes.Length - 1)
            {
                dblSByte /= 1024;
                i++;
            }
            return $"{dblSByte:0.##} {suffixes[i]}";
        }
    }
}