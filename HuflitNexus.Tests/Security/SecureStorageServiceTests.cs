using System;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Core.Security;
using Xunit;

namespace HuflitNexus.Tests.Security
{
    /// <summary>
    /// Integration tests for verifying local AES-encrypted file storage.
    /// </summary>
    public class SecureStorageServiceTests
    {
        [Fact]
        public async Task SaveAndLoadToken_ShouldPersistAndDecryptCorrectly()
        {
            // Arrange
            Console.WriteLine("[APP LOG] MODULE: SecureStorageServiceTests | ACTION: Initializing Test | STATUS: EXECUTING");
            
            SecureStorageService storageService = new SecureStorageService();
            DateTime testTime = DateTime.UtcNow;
            
            MoodleAuthData testData = new MoodleAuthData
            {
                Token = "test_token_8a7b6c5d4e3f2a1",
                AcquiredAt = testTime
            };

            // Act
            Console.WriteLine("[APP LOG] MODULE: SecureStorageServiceTests | ACTION: Executing Save Pipeline | STATUS: EXECUTING");
            await storageService.SaveTokenAsync(testData);
            
            Console.WriteLine("[APP LOG] MODULE: SecureStorageServiceTests | ACTION: Executing Load Pipeline | STATUS: EXECUTING");
            MoodleAuthData? loadedData = await storageService.LoadTokenAsync();

            // Assert
            Assert.NotNull(loadedData);
            Assert.Equal(testData.Token, loadedData.Token);
            // Verify time up to the second to account for serialization truncation
            Assert.Equal(testData.AcquiredAt.ToString("yyyyMMddHHmmss"), loadedData.AcquiredAt.ToString("yyyyMMddHHmmss"));
            
            Console.WriteLine("[APP LOG] MODULE: SecureStorageServiceTests | ACTION: Token Validation | STATUS: SUCCESS");
        }
    }
}