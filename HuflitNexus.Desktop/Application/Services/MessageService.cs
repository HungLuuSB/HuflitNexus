using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Core.Security;
using HuflitNexus.Desktop.Domain.Interfaces;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Application.Services
{
    public class MessageService
    {
        private readonly IMoodleRepository _repository;
        private readonly SecureStorageService _storage;
        private readonly UserService _userService;

        public MessageService(IMoodleRepository repository, SecureStorageService storage, UserService userService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        private async Task<string> GetTokenAsync()
        {
            var auth = await _storage.LoadTokenAsync();
            return auth?.Token ?? string.Empty;
        }

        public async Task<List<MoodleConversation>> GetConversationsAsync()
        {
            string token = await GetTokenAsync();
            if (string.IsNullOrEmpty(token)) return new List<MoodleConversation>();

            var profile = await _userService.GetUserProfileAsync();
            if (profile == null) return new List<MoodleConversation>();

            var response = await _repository.GetConversationsAsync(token, profile.UserId);
            return response?.Conversations ?? new List<MoodleConversation>();
        }

        public async Task<MoodleMessagesResponse?> GetMessagesAsync(int conversationId)
        {
            string token = await GetTokenAsync();
            if (string.IsNullOrEmpty(token)) return null;

            var profile = await _userService.GetUserProfileAsync();
            if (profile == null) return null;

            return await _repository.GetConversationMessagesAsync(token, profile.UserId, conversationId);
        }

        public async Task<bool> SendMessageAsync(int conversationId, string text)
        {
            string token = await GetTokenAsync();
            if (string.IsNullOrEmpty(token)) return false;

            return await _repository.SendMessageAsync(token, conversationId, text);
        }
    }
}