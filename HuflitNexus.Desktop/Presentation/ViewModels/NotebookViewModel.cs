using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using HuflitNexus.Desktop.Application.Services;
using HuflitNexus.Desktop.Domain.Models;
using HuflitNexus.Desktop.Domain.Models.External;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class NotebookViewModel : ViewModelBase
    {
        private readonly NoteService _noteService;
        private NoteMetadata? _selectedNote;
        private string _noteContent = string.Empty;
        private bool _isEditing = true;
        private string _searchQuery = string.Empty;

        // The Master list and the Filtered list for the UI
        private List<NoteMetadata> _allNotes = new();
        public ObservableCollection<NoteMetadata> FilteredNotes { get; } = new();

        public NoteMetadata? SelectedNote
        {
            get => _selectedNote;
            set
            {
                // Auto-save the previous note before switching
                if (_selectedNote != null)
                {
                    _ = _noteService.SaveNoteAsync(_selectedNote, NoteContent);
                }
                
                if (SetProperty(ref _selectedNote, value))
                {
                    _ = LoadSelectedNoteContentAsync();
                }
            }
        }

        public string NoteContent { get => _noteContent; set => SetProperty(ref _noteContent, value); }
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }
        
        public string SearchQuery 
        { 
            get => _searchQuery; 
            set 
            {
                SetProperty(ref _searchQuery, value);
                FilterNotes();
            }
        }

        public NotebookViewModel(NoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task LoadAsync()
        {
            _allNotes = await _noteService.GetVaultIndexAsync();
            FilterNotes();
        }

        private void FilterNotes()
        {
            FilteredNotes.Clear();
            var query = _allNotes.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                query = query.Where(n => n.Title.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase) || 
                                         n.PreviewText.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase));
            }

            foreach (var note in query) FilteredNotes.Add(note);
        }

        private async Task LoadSelectedNoteContentAsync()
        {
            if (_selectedNote == null)
            {
                NoteContent = string.Empty;
                return;
            }
            NoteContent = await _noteService.ReadNoteContentAsync(_selectedNote.Id);
        }

        public async Task CreateNewNoteAsync()
        {
            var newNote = await _noteService.CreateNoteAsync();
            _allNotes.Insert(0, newNote); // Add to top
            FilterNotes();
            SelectedNote = newNote;
            IsEditing = true;
        }

        public void ToggleEditMode()
        {
            IsEditing = !IsEditing;
            if (!IsEditing && SelectedNote != null)
            {
                _ = _noteService.SaveNoteAsync(SelectedNote, NoteContent);
            }
        }
    }
}