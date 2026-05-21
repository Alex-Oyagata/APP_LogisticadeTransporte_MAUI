using APP_LogisticadeTransporte_MAUI.Models;
using SQLite;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace APP_LogisticadeTransporte_MAUI.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _connection;

        public DatabaseService()
        {
        }

        private async Task InitAsync()
        {
            if (_connection != null)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "Logistica.db3");
            _connection = new SQLiteAsyncConnection(databasePath);

            await _connection.CreateTableAsync<Viaje>();
            await _connection.CreateTableAsync<Parada>();
        }

        // --- Viajes ---
        public async Task<List<Viaje>> GetViajesAsync()
        {
            await InitAsync();
            return await _connection.Table<Viaje>().ToListAsync();
        }

        public async Task<Viaje> GetViajeByIdAsync(int id)
        {
            await InitAsync();
            return await _connection.Table<Viaje>().Where(v => v.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> SaveViajeAsync(Viaje viaje)
        {
            await InitAsync();
            if (viaje.Id != 0)
            {
                return await _connection.UpdateAsync(viaje);
            }
            else
            {
                return await _connection.InsertAsync(viaje);
            }
        }

        public async Task<int> DeleteViajeAsync(Viaje viaje)
        {
            await InitAsync();
            
            // Integridad referencial: Eliminar paradas asociadas
            var paradas = await GetParadasByViajeIdAsync(viaje.Id);
            foreach (var parada in paradas)
            {
                await _connection.DeleteAsync(parada);
            }

            return await _connection.DeleteAsync(viaje);
        }

        // --- Paradas ---
        public async Task<List<Parada>> GetParadasByViajeIdAsync(int viajeId)
        {
            await InitAsync();
            return await _connection.Table<Parada>().Where(p => p.ViajeId == viajeId).ToListAsync();
        }

        public async Task<int> SaveParadaAsync(Parada parada)
        {
            await InitAsync();
            if (parada.Id != 0)
            {
                return await _connection.UpdateAsync(parada);
            }
            else
            {
                return await _connection.InsertAsync(parada);
            }
        }

        public async Task<int> DeleteParadaAsync(Parada parada)
        {
            await InitAsync();
            return await _connection.DeleteAsync(parada);
        }
    }
}
