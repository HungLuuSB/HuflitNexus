using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class MessageViewModel : ViewModelBase
    {
        public MoodleMessage Message { get; }
        public bool IsSender { get; }

        public MessageViewModel(MoodleMessage message, int currentUserId)
        {
            Message = message;
            IsSender = message.UserIdFrom == currentUserId;
        }
    }

    public class MessagesViewModel : ViewModelBase
    {
        private readonly MessageService _messageService;
        private readonly UserService _userService;
        private MoodleConversation? _selectedConversation;
        private string _messageInput = string.Empty;
        private int _currentUserId;

        public ObservableCollection<MoodleConversation> Conversations { get; } = new();
        public ObservableCollection<MessageViewModel> Messages { get; } = new();

        public MoodleConversation? SelectedConversation
        {
            get => _selectedConversation;
            set
            {
                SetProperty(ref _selectedConversation, value);
                _ = LoadMessagesAsync();
            }
        }

        public string MessageInput
        {
            get => _messageInput;
            set => SetProperty(ref _messageInput, value);
        }

        public MessagesViewModel(MessageService messageService, UserService userService)
        {
            _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        public async Task LoadConversationsAsync()
        {
            var profile = await _userService.GetUserProfileAsync();
            if (profile == null) return;
            _currentUserId = profile.UserId;

            var conversations = await _messageService.GetConversationsAsync();
            Conversations.Clear();
            foreach (var conversation in conversations)
            {
                if (string.IsNullOrWhiteSpace(conversation.Name))
                {
                    var otherMember = conversation.Members.FirstOrDefault(m => m.Id != _currentUserId);
                    if (otherMember != null)
                    {
                        conversation.Name = otherMember.Fullname;
                        conversation.ImageUrl = string.IsNullOrWhiteSpace(otherMember.ProfileImageUrlSmall) 
                                                ? otherMember.ProfileImageUrl 
                                                : otherMember.ProfileImageUrlSmall;
                    }
                    else 
                    {
                        conversation.Name = "Unknown User";
                    }
                }

                if (string.IsNullOrWhiteSpace(conversation.Subname) && conversation.Messages.Any())
                {
                    var lastMessage = conversation.Messages.OrderByDescending(m => m.TimeCreated).First().Text;
                    conversation.Subname = lastMessage.Length > 30 ? lastMessage.Substring(0, 30) + "..." : lastMessage;
                }
                else if (string.IsNullOrWhiteSpace(conversation.Subname))
                {
                    conversation.Subname = "No recent messages";
                }

                Conversations.Add(conversation);
            }
        }

        private async Task LoadMessagesAsync()
        {
            if (SelectedConversation == null) return;

            var messageResponse = await _messageService.GetMessagesAsync(SelectedConversation.Id);
            Messages.Clear();
            if (messageResponse?.Messages != null)
            {
                foreach (var message in messageResponse.Messages.OrderBy(m => m.TimeCreated))
                {
                    Messages.Add(new MessageViewModel(message, _currentUserId));
                }
            }
        }

        public async Task SendMessageCommand()
        {
            if (SelectedConversation == null || string.IsNullOrWhiteSpace(MessageInput)) return;

            bool success = await _messageService.SendMessageAsync(SelectedConversation.Id, MessageInput);
            if (success)
            {
                MessageInput = string.Empty;
                await LoadMessagesAsync();
            }
        }
    }
}