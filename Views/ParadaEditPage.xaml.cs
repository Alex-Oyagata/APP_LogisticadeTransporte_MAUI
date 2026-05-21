using APP_LogisticadeTransporte_MAUI.ViewModels;

namespace APP_LogisticadeTransporte_MAUI.Views
{
    public partial class ParadaEditPage : ContentPage
    {
        public ParadaEditPage(ParadaEditViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
