using HotelVistaReal.Entidades;

namespace HotelVistaReal.Datos
{
    public interface iHabitacionDatos
    {
        void Insertar(Habitacion habitacion);

        List<Habitacion> ObtenerTodas();

        Habitacion BuscarPorNumero(int numeroHabitacion);

        Habitacion BuscarPorId(int idHabitacion);

        // Habitaciones sin reservaciones activas que choquen con las fechas indicadas
        List<Habitacion> ObtenerDisponiblesEntre(DateTime entrada, DateTime salida);

        void Actualizar(Habitacion habitacion);

        void Eliminar(int idHabitacion);
    }
}
