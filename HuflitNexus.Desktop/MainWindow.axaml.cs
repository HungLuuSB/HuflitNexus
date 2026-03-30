using System;
using Avalonia.Controls;
using HuflitNexus.Desktop.Presentation.ViewModels;

namespace HuflitNexus.Desktop
{
    /// <summary>
    /// The code-behind for the primary application window.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Dependency-injected constructor for runtime execution.
        /// </summary>
        /// <param name="viewModel">The initialized MainViewModel.</param>
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));

            // Trigger the course fetching logic immediately after the window renders
        }

        /// <summary>
        /// Parameterless constructor strictly required by the Avalonia XAML Visual Designer.
        /// Do not remove this, or the IDE previewer will crash.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}