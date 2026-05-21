using SQLite;
using System;

namespace APP_LogisticadeTransporte_MAUI.Models
{
    [Table("Paradas")]
    public class Parada
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int ViajeId { get; set; }

        public string Cliente { get; set; }
        public string Direccion { get; set; }
        public DateTime HoraEstimada { get; set; }
        public string EstadoEntrega { get; set; }
    }
}
