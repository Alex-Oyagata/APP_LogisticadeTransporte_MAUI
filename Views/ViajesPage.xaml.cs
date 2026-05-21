using APP_LogisticadeTransporte_MAUI.ViewModels;

namespace APP_LogisticadeTransporte_MAUI.Views
{
    public partial class ViajesPage : ContentPage
    {
        private readonly ViajesViewModel _viewModel;

        public ViajesPage(ViajesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadViajesAsync();
        }
    }
}
