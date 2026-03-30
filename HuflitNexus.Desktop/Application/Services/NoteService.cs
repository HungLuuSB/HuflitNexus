using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using HuflitNexus.Desktop.Domain.Models;
using HuflitNexus.Desktop.Domain.Models.External;

namespace HuflitNexus.Desktop.Application.Services
{
    public class NoteService
    {
        private readonly string _vaultDirectory;
        private readonly string _indexPath;
        private List<NoteMetadata> _cachedIndex = new();

        public NoteService()
        {
            // Set up the ~/.local/share/HuflitNexus/Vault directory
            string basePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _vaultDirectory = Path.Combine(basePath, "HuflitNexus", "Vault");
            _indexPath = Path.Combine(_vaultDirectory, "vault_index.json");
            
            if (!Directory.Exists(_vaultDirectory))
            {
                Directory.CreateDirectory(_vaultDirectory);
            }
        }

        /// <summary>
        /// Loads the JSON index. This is extremely fast and lightweight.
        /// </summary>
        public async Task<List<NoteMetadata>> GetVaultIndexAsync()
        {
            if (!File.Exists(_indexPath)) return new List<NoteMetadata>();

            try
            {
                using var stream = File.OpenRead(_indexPath);
                _cachedIndex = await JsonSerializer.DeserializeAsync<List<NoteMetadata>>(stream) ?? new List<NoteMetadata>();
            }
            catch
            {
                _cachedIndex = new List<NoteMetadata>();
            }
            
            return _cachedIndex.OrderByDescending(n => n.LastModified).ToList();
        }

        private async Task SaveIndexAsync()
        {
            using var stream = File.Create(_indexPath);
            await JsonSerializer.SerializeAsync(stream, _cachedIndex, new JsonSerializerOptions { WriteIndented = true });
        }

        public async Task<NoteMetadata> CreateNoteAsync(int? courseId = null)
        {
            var note = new NoteMetadata { CourseId = courseId };
            _cachedIndex.Add(note);
            
            // Create the empty markdown file
            await File.WriteAllTextAsync(Path.Combine(_vaultDirectory, $"{note.Id}.md"), "");
            await SaveIndexAsync();
            
            return note;
        }

        public async Task<string> ReadNoteContentAsync(string id)
        {
            string filePath = Path.Combine(_vaultDirectory, $"{id}.md");
            return File.Exists(filePath) ? await File.ReadAllTextAsync(filePath) : string.Empty;
        }

        public async Task SaveNoteAsync(NoteMetadata metadata, string content)
        {
            // 1. Save the actual markdown text
            string filePath = Path.Combine(_vaultDirectory, $"{metadata.Id}.md");
            await File.WriteAllTextAsync(filePath, content);

            // 2. Update the metadata index
            var existing = _cachedIndex.FirstOrDefault(n => n.Id == metadata.Id);
            if (existing != null)
            {
                existing.Title = metadata.Title;
                existing.LastModified = DateTime.Now;
                existing.IsStarred = metadata.IsStarred;
                
                // Extract the first 50 chars for the UI preview
                existing.PreviewText = content.Length > 50 
                    ? content.Substring(0, 50).Replace("\n", " ") + "..." 
                    : content.Replace("\n", " ");
                    
                await SaveIndexAsync();
            }
        }
        
        public async Task DeleteNoteAsync(string id)
        {
            var note = _cachedIndex.FirstOrDefault(n => n.Id == id);
            if (note != null)
            {
                _cachedIndex.Remove(note);
                await SaveIndexAsync();
                
                string filePath = Path.Combine(_vaultDirectory, $"{id}.md");
                if (File.Exists(filePath)) File.Delete(filePath);
            }
        }
    }
}