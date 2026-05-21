using APP_LogisticadeTransporte_MAUI.ViewModels;

namespace APP_LogisticadeTransporte_MAUI.Views
{
    public partial class ViajeEditPage : ContentPage
    {
        public ViajeEditPage(ViajeEditViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
