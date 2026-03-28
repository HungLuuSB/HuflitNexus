using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HuflitNexus.Desktop.Core.Security;

public class MoodleAuthData

{
    public string Token { get; set; } = string.Empty;

    public DateTime AcquiredAt { get; set; }
}

public class SecureStorageService

{
    private readonly string _storageDirectory;

    private readonly string _filePath;


// 1. CHANGED: Cache the actual MoodleAuthData object, not just a string

    private MoodleAuthData? _cachedAuthData;

    private readonly SemaphoreSlim _cacheLock = new(1, 1);


    private readonly byte[] _aesKey =
        { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16 };

    private readonly byte[] _aesIv =
        { 0x16, 0x15, 0x14, 0x13, 0x12, 0x11, 0x10, 0x09, 0x08, 0x07, 0x06, 0x05, 0x04, 0x03, 0x02, 0x01 };


    public SecureStorageService()

    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        _storageDirectory = Path.Combine(localAppData, "HuflitNexus");

        _filePath = Path.Combine(_storageDirectory, "auth.dat");


        if (!Directory.Exists(_storageDirectory)) Directory.CreateDirectory(_storageDirectory);
    }


    public async Task SaveTokenAsync(MoodleAuthData data)

    {
        if (data == null) throw new ArgumentNullException(nameof(data));


// 2. ADDED: Update the memory cache immediately when saving a new token

        _cachedAuthData = data;


        Console.WriteLine(
            "[APP LOG] MODULE: SecureStorageService | ACTION: Encrypting and saving token | STATUS: EXECUTING");


        var json = JsonSerializer.Serialize(data);

        using var aes = Aes.Create();

        aes.Key = _aesKey;

        aes.IV = _aesIv;


        using var fileStream = new FileStream(_filePath, FileMode.Create);

        using var cryptoStream = new CryptoStream(fileStream, aes.CreateEncryptor(), CryptoStreamMode.Write);

        using var writer = new StreamWriter(cryptoStream);


        await writer.WriteAsync(json);


        Console.WriteLine("[APP LOG] MODULE: SecureStorageService | ACTION: Token saved | STATUS: SUCCESS");
    }


    public async Task<MoodleAuthData?> LoadTokenAsync()

    {
        if (_cachedAuthData != null) return _cachedAuthData;


// 1. ADD ConfigureAwait(false) HERE

        await _cacheLock.WaitAsync().ConfigureAwait(false);


        try

        {
            if (_cachedAuthData != null) return _cachedAuthData;


            if (!File.Exists(_filePath)) return null;


            Console.WriteLine("[APP LOG] MODULE: SecureStorageService | ACTION: Decrypting token | STATUS: EXECUTING");


            using var aes = Aes.Create();

            aes.Key = _aesKey;

            aes.IV = _aesIv;


            using var fileStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            using var cryptoStream = new CryptoStream(fileStream, aes.CreateDecryptor(), CryptoStreamMode.Read);

            using var reader = new StreamReader(cryptoStream);


// 2. ADD ConfigureAwait(false) HERE

            var json = await reader.ReadToEndAsync().ConfigureAwait(false);


            Console.WriteLine("[APP LOG] MODULE: SecureStorageService | ACTION: Token decrypted | STATUS: SUCCESS");


            _cachedAuthData = JsonSerializer.Deserialize<MoodleAuthData>(json);

            return _cachedAuthData;
        }

        catch (Exception ex)

        {
            Console.WriteLine(
                $"[APP LOG] MODULE: SecureStorageService | ACTION: Decryption Failed | STATUS: FAILED | ERROR: {ex.Message}");

            return null;
        }

        finally

        {
            _cacheLock.Release();
        }
    }


// 5. ADDED: A helper method for the future when we implement Point 5 (Auth Guard / Logout)

    public void ClearToken()

    {
        _cachedAuthData = null;

        if (File.Exists(_filePath))

        {
            File.Delete(_filePath);

            Console.WriteLine("[APP LOG] MODULE: SecureStorageService | ACTION: Token deleted | STATUS: SUCCESS");
        }
    }
}