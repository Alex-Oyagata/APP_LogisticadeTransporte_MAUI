using APP_LogisticadeTransporte_MAUI.Models;
using APP_LogisticadeTransporte_MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System;

namespace APP_LogisticadeTransporte_MAUI.ViewModels
{
    [QueryProperty(nameof(Viaje), "Viaje")]
    public partial class ViajeEditViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private bool _isEditing;

        [ObservableProperty]
        private Viaje _viaje;

        public ViajeEditViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Viaje = new Viaje { FechaInicio = DateTime.Now, Estado = "Pendiente" };
            _isEditing = false;
        }

        partial void OnViajeChanged(Viaje value)
        {
            if (value != null && value.Id != 0 && !_isEditing)
            {
                _isEditing = true;
                // Evitamos afectar la referencia original hasta guardar
                Viaje = new Viaje
                {
                    Id = value.Id,
                    CodigoViaje = value.CodigoViaje,
                    Conductor = value.Conductor,
                    Vehiculo = value.Vehiculo,
                    FechaInicio = value.FechaInicio,
                    Estado = value.Estado
                };
            }
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Viaje.CodigoViaje) || string.IsNullOrWhiteSpace(Viaje.Conductor))
            {
                await Shell.Current.DisplayAlert("Error", "Debe llenar los campos requeridos (Código y Conductor).", "OK");
                return;
            }

            await _databaseService.SaveViajeAsync(Viaje);
            await Shell.Current.GoToAsync("..");
        }
    }
}
