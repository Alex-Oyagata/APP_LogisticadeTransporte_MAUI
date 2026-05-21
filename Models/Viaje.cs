using SQLite;
using System;

namespace APP_LogisticadeTransporte_MAUI.Models
{
    [Table("Viajes")]
    public class Viaje
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string CodigoViaje { get; set; }
        public string Conductor { get; set; }
        public string Vehiculo { get; set; }
        public DateTime FechaInicio { get; set; }
        public string Estado { get; set; }
    }
}
