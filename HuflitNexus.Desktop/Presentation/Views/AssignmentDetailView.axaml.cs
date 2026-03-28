using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using HuflitNexus.Desktop.Presentation.ViewModels;

namespace HuflitNexus.Desktop.Presentation.Views
{
    /// <summary>
    /// Code-behind for the AssignmentDetailView, responsible for executing native OS interactions.
    /// </summary>
    public partial class AssignmentDetailView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AssignmentDetailView"/> class.
        /// </summary>
        public AssignmentDetailView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the click event for the file selection button, invoking the native Avalonia StorageProvider.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        private async void OnSelectFileClicked(object? sender, RoutedEventArgs e)
        {
            // Resolve the TopLevel window context required for OS dialogs
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null)
            {
                Console.WriteLine("[ERROR] AssignmentDetailView: Failed to resolve TopLevel window context.");
                return;
            }

            // Configure and await the native file picker dialog
            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Select Submission File",
                AllowMultiple = false
            });

            // Extract the local path and relay it to the DataContext (ViewModel)
            if (files != null && files.Count >= 1)
            {
                if (files[0].TryGetLocalPath() is string localPath)
                {
                    if (this.DataContext is AssignmentDetailViewModel viewModel)
                    {
                        Console.WriteLine($"[INFO] AssignmentDetailView: File selected via OS Picker: {localPath}");
                        viewModel.SetSelectedFile(localPath);
                    }
                }
                else
                {
                    Console.WriteLine("[WARN] AssignmentDetailView: Selected file does not have a valid local path.");
                }
            }
        }
    }
}