1. Tabla Maestro: 'Viajes'
- Campos: 
  * Id (Primary Key, AutoIncrement)
  * CodigoViaje (String)
  * Conductor (String)
  * Vehiculo (String)
  * FechaInicio (DateTime)
  * Estado (String: 'Pendiente', 'En Ruta', 'Completado')

2. Tabla Detalle: 'Paradas'
- Campos:
  * Id (Primary Key, AutoIncrement)
  * ViajeId (Integer, Foreign Key que apunta a Viajes.Id)
  * Cliente (String)
  * Direccion (String)
  * HoraEstimada (DateTime)
  * EstadoEntrega (String: 'Pendiente', 'Entregado', 'Novedad')

Requerimientos de la Aplicación:
- Arquitectura: Implementa el patrón MVVM (Model-View-ViewModel) limpio.
- Usamos 'sqlite-net-pcl' para gestionar la base de datos local y las operaciones CRUD de ambas tablas.
- Interfaz de Usuario (XAML):
  * Vista Principal: Una lista de Viajes con filtros por Estado y opción de Crear/Editar un viaje.
  * Vista de Detalle: Al seleccionar un viaje, debe abrir una pantalla que muestre los datos de las paradas de ese viaje.

  Evidencia de Ejecucion:
  
  <img width="1919" height="1079" alt="image" src="https://github.com/user-attachments/assets/e71bca71-231e-4aa5-a3c2-5c7fc8487df5" />

  lista de viajes, con sus respectivos botones crud:
  
  <img width="442" height="836" alt="image" src="https://github.com/user-attachments/assets/1f9445ce-a7bf-43e4-8962-600c42cb7051" />

  Detalle de cada viaje "Paradas" con sus respectivos botones crud:
  
  <img width="443" height="831" alt="image" src="https://github.com/user-attachments/assets/f6f8a3b4-930b-4476-8d80-ca5e3cb23981" />

