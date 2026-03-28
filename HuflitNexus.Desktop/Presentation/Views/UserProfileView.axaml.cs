using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using HuflitNexus.Desktop.Presentation.ViewModels;

namespace HuflitNexus.Desktop.Presentation.Views
{
    public partial class UserProfileView : UserControl
    {
        public UserProfileView()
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

            if (DataContext is UserProfileViewModel viewModel)
            {
                await viewModel.LoadAsync();
            }
        }
    }
}