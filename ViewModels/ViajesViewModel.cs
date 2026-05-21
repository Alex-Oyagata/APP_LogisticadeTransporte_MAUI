using APP_LogisticadeTransporte_MAUI.Models;
using APP_LogisticadeTransporte_MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace APP_LogisticadeTransporte_MAUI.ViewModels
{
    public partial class ViajesViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private ObservableCollection<Viaje> _viajes;

        [ObservableProperty]
        private string _filtroEstado;

        private List<Viaje> _todosLosViajes;

        public ViajesViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Viajes = new ObservableCollection<Viaje>();
            FiltroEstado = "Todos";
        }

        [RelayCommand]
        public async Task LoadViajesAsync()
        {
            _todosLosViajes = await _databaseService.GetViajesAsync();
            AplicarFiltro();
        }

        partial void OnFiltroEstadoChanged(string value)
        {
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (_todosLosViajes == null) return;

            if (string.IsNullOrEmpty(FiltroEstado) || FiltroEstado == "Todos")
            {
                Viajes = new ObservableCollection<Viaje>(_todosLosViajes);
            }
            else
            {
                Viajes = new ObservableCollection<Viaje>(_todosLosViajes.Where(v => v.Estado == FiltroEstado));
            }
        }

        [RelayCommand]
        public async Task AddViajeAsync()
        {
            await Shell.Current.GoToAsync("ViajeEditPage");
        }

        [RelayCommand]
        public async Task EditViajeAsync(Viaje viaje)
        {
            if (viaje == null) return;
            var navigationParameter = new Dictionary<string, object>
            {
                { "Viaje", viaje }
            };
            await Shell.Current.GoToAsync("ViajeEditPage", navigationParameter);
        }

        [RelayCommand]
        public async Task DeleteViajeAsync(Viaje viaje)
        {
            if (viaje == null) return;
            var confirm = await Shell.Current.DisplayAlert("Confirmar", $"¿Desea eliminar el viaje {viaje.CodigoViaje}?", "Sí", "No");
            if (confirm)
            {
                await _databaseService.DeleteViajeAsync(viaje);
                await LoadViajesAsync();
            }
        }
        
        [RelayCommand]
        public async Task GoToDetailsAsync(Viaje viaje)
        {
            if (viaje == null) return;
            var navigationParameter = new Dictionary<string, object>
            {
                { "Viaje", viaje }
            };
            await Shell.Current.GoToAsync("ViajeDetailPage", navigationParameter);
        }
    }
}
