using System.Threading.Tasks;
using HuflitNexus.Desktop.Core.Security;
using HuflitNexus.Desktop.Domain.Interfaces;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Application.Services
{
    public class UserService
    {
        private readonly IMoodleRepository _repository;
        private readonly SecureStorageService _storage;

        public UserService(IMoodleRepository repository, SecureStorageService storage)
        {
            _repository = repository;
            _storage = storage;
        }

        public async Task<MoodleSiteInfo?> GetUserProfileAsync()
        {
            var auth = await _storage.LoadTokenAsync();
            if (auth == null) return null;
            return await _repository.GetSiteInfoAsync(auth.Token);
        }
    }
}