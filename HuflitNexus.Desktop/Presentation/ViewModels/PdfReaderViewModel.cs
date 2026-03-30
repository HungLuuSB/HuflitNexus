using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Docnet.Core;
using Docnet.Core.Models;
using SkiaSharp;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;
using HuflitNexus.Desktop.Application.Services;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    public class PdfReaderViewModel : ViewModelBase
    {
        // Add these to your properties
        private readonly NoteService _noteService;
        private int _moduleId; // Pass this in when navigating!
        
        private readonly CourseService _courseService;
        private readonly MainViewModel _mainViewModel; // Reference to navigate back
        
        private string _documentTitle = "Loading...";
        private bool _isHighlightMode;
        private byte[]? _pdfBytes; // Store the bytes for downloading

        public string DocumentTitle { get => _documentTitle; set => SetProperty(ref _documentTitle, value); }

        // --- MISSING SYMBOL: HighlightModeColor ---
        // Changes the icon color when highlight mode is active
        public string HighlightModeColor => _isHighlightMode ? "#FFD700" : "White"; 

        public ObservableCollection<AvaloniaBitmap> Pages { get; } = new();

        public PdfReaderViewModel(CourseService courseService, MainViewModel mainViewModel)
        {
            _courseService = courseService;
            _mainViewModel = mainViewModel;
        }

        // --- MISSING SYMBOL: CloseReader ---
        public void CloseReader()
        {
            _mainViewModel.GoBack();
        } 

        public void ToggleHighlightMode()
        {
            _isHighlightMode = !_isHighlightMode;
            OnPropertyChanged(nameof(HighlightModeColor));
        }

        public async Task LoadRemotePdfAsync(string url, string fileName, int moduleId)
        {
            _moduleId = moduleId; // Save the ID so we know where to save later
            DocumentTitle = $"Downloading {fileName}...";
            
            try
            {
                string token = await _courseService.GetSavedTokenAsync();
                string authenticatedUrl = $"{url}{(url.Contains('?') ? "&" : "?")}token={token}";

                Console.WriteLine($"[PDF] Attempting to download from: {authenticatedUrl}");

                using var client = new System.Net.Http.HttpClient();
                _pdfBytes = await client.GetByteArrayAsync(authenticatedUrl);
        
                Console.WriteLine($"[PDF] Success: Downloaded {_pdfBytes.Length} bytes.");

                // If the file is smaller than 2KB, it's almost certainly an HTML login page, not a PDF.
                if (_pdfBytes.Length < 2000)
                {
                    string rawString = System.Text.Encoding.UTF8.GetString(_pdfBytes);
                    Console.WriteLine($"[PDF FATAL] Received HTML instead of PDF. First 100 chars: {rawString.Substring(0, Math.Min(100, rawString.Length))}");
                    DocumentTitle = "Error: Authentication failed (Received HTML)";
                    return;
                }
        
                DocumentTitle = fileName;
                await RenderPdfPages(_pdfBytes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PDF ERROR] {ex.Message}\n{ex.StackTrace}");
                DocumentTitle = $"Error: {ex.Message}";
            }
        }

        private async Task RenderPdfPages(byte[] bytes)
{
    Dispatcher.UIThread.Post(() => Pages.Clear());
    
    await Task.Run(() =>
    {
        try
        {
            // REMOVED 'using' - DocLib.Instance must stay alive for the app lifecycle
            var library = DocLib.Instance;
            using var docReader = library.GetDocReader(bytes, new PageDimensions(2.0d));
            
            int pageCount = docReader.GetPageCount();

            for (int i = 0; i < pageCount; i++)
            {
                using var pageReader = docReader.GetPageReader(i);
                
                int width = pageReader.GetPageWidth();
                int height = pageReader.GetPageHeight();

                // 1. OPAQUE Alpha ensures we don't accidentally render transparent PDFs as blank
                var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Opaque);
                
                using var image = SKImage.FromPixelCopy(info, pageReader.GetImage());
                using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                
                // 2. Extract the raw bytes on the background thread
                byte[] pngBytes = data.ToArray();
                
                // 3. Delegate the actual UI object creation to the Main UI Thread
                Dispatcher.UIThread.Post(() => 
                {
                    try
                    {
                        using var ms = new MemoryStream(pngBytes);
                        var avaloniaBitmap = new AvaloniaBitmap(ms);
                        Pages.Add(avaloniaBitmap);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[UI ERROR] Failed to create bitmap: {ex.Message}");
                    }
                });
            }
        }
        catch (Exception ex)
        {
            Dispatcher.UIThread.Post(() => DocumentTitle = $"Render Error: {ex.Message}");
        }
    });
}

        public async Task DownloadFileAsync()
        {
            if (_pdfBytes == null) return;

            // Get the Window instance from the Application Lifetime
            if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var topLevel = TopLevel.GetTopLevel(desktop.MainWindow);
                if (topLevel == null) return;

                var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = "Save Document",
                    SuggestedFileName = DocumentTitle,
                    DefaultExtension = ".pdf",
                    FileTypeChoices = new[] { FilePickerFileTypes.Pdf }
                });

                if (file != null)
                {
                    await using var stream = await file.OpenWriteAsync();
                    await stream.WriteAsync(_pdfBytes);
                }
            }
        }
    }
}