using APP_LogisticadeTransporte_MAUI.Models;
using APP_LogisticadeTransporte_MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace APP_LogisticadeTransporte_MAUI.ViewModels
{
    [QueryProperty(nameof(Viaje), "Viaje")]
    public partial class ViajeDetailViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private Viaje _viaje;

        [ObservableProperty]
        private ObservableCollection<Parada> _paradas;

        public ViajeDetailViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Paradas = new ObservableCollection<Parada>();
        }

        partial void OnViajeChanged(Viaje value)
        {
            if (value != null)
            {
                LoadParadasAsync().ConfigureAwait(false);
            }
        }

        [RelayCommand]
        public async Task LoadParadasAsync()
        {
            if (Viaje == null) return;
            var paradas = await _databaseService.GetParadasByViajeIdAsync(Viaje.Id);
            Paradas = new ObservableCollection<Parada>(paradas);
        }

        [RelayCommand]
        public async Task AddParadaAsync()
        {
            if (Viaje == null) return;
            var parada = new Parada { ViajeId = Viaje.Id, EstadoEntrega = "Pendiente", HoraEstimada = System.DateTime.Now };
            var navParams = new Dictionary<string, object> { { "Parada", parada } };
            await Shell.Current.GoToAsync("ParadaEditPage", navParams);
        }

        [RelayCommand]
        public async Task EditParadaAsync(Parada parada)
        {
            if (parada == null) return;
            var navParams = new Dictionary<string, object> { { "Parada", parada } };
            await Shell.Current.GoToAsync("ParadaEditPage", navParams);
        }
        
        [RelayCommand]
        public async Task DeleteParadaAsync(Parada parada)
        {
            if (parada == null) return;
            var confirm = await Shell.Current.DisplayAlert("Confirmar", $"¿Desea eliminar la parada para {parada.Cliente}?", "Sí", "No");
            if (confirm)
            {
                await _databaseService.DeleteParadaAsync(parada);
                await LoadParadasAsync();
            }
        }
    }
}
