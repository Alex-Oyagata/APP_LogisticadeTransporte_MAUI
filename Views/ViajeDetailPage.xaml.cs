using APP_LogisticadeTransporte_MAUI.ViewModels;

namespace APP_LogisticadeTransporte_MAUI.Views
{
    public partial class ViajeDetailPage : ContentPage
    {
        private readonly ViajeDetailViewModel _viewModel;

        public ViajeDetailPage(ViajeDetailViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (_viewModel.Viaje != null)
            {
                await _viewModel.LoadParadasAsync();
            }
        }
    }
}
