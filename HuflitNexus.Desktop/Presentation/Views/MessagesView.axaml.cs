using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using HuflitNexus.Desktop.Presentation.ViewModels;

namespace HuflitNexus.Desktop.Presentation.Views
{
    public partial class MessagesView : UserControl
    {
        public MessagesView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        protected override async void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);

            if (DataContext is MessagesViewModel viewModel)
            {
                await viewModel.LoadConversationsAsync();
            }
        }
    }
}