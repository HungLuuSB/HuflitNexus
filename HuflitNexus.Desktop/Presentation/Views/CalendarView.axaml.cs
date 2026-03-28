using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using HuflitNexus.Desktop.Presentation.ViewModels;

namespace HuflitNexus.Desktop.Presentation.Views
{
    /// <summary>
    /// Interaction logic for the CalendarView. 
    /// Manages the lifecycle of the view and triggers data loading.
    /// </summary>
    public partial class CalendarView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarView"/> class.
        /// </summary>
        public CalendarView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes the Avalonia component.
        /// </summary>
        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        /// <summary>
        /// Automatically calls LoadAsync on the ViewModel when the user navigates to this page.
        /// </summary>
        /// <param name="e">The attachment event arguments.</param>
        protected override async void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);

            if (DataContext is CalendarViewModel viewModel)
            {
                await viewModel.LoadAsync();
            }
        }
    }
}