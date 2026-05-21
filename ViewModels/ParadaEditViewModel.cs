using APP_LogisticadeTransporte_MAUI.Models;
using APP_LogisticadeTransporte_MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;

namespace APP_LogisticadeTransporte_MAUI.ViewModels
{
    [QueryProperty(nameof(Parada), "Parada")]
    public partial class ParadaEditViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private bool _isEditing;

        [ObservableProperty]
        private Parada _parada;

        public ParadaEditViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _isEditing = false;
        }

        partial void OnParadaChanged(Parada value)
        {
            if (value != null && !_isEditing)
            {
                _isEditing = true;
                Parada = new Parada
                {
                    Id = value.Id,
                    ViajeId = value.ViajeId,
                    Cliente = value.Cliente,
                    Direccion = value.Direccion,
                    HoraEstimada = value.HoraEstimada,
                    EstadoEntrega = value.EstadoEntrega
                };
            }
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Parada.Cliente) || string.IsNullOrWhiteSpace(Parada.Direccion))
            {
                await Shell.Current.DisplayAlert("Error", "Debe llenar los campos Cliente y Dirección.", "OK");
                return;
            }

            await _databaseService.SaveParadaAsync(Parada);
            await Shell.Current.GoToAsync("..");
        }
    }
}
