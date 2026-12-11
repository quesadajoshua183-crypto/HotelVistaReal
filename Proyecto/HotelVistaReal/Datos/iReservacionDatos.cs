using HotelVistaReal.Entidades;

namespace HotelVistaReal.Datos
{
    public interface iReservacionDatos
    {
        // Devuelve el Id de la reservación creada
        int Insertar(Reservacion reservacion);

        List<Reservacion> ObtenerTodas();

        List<Reservacion> ObtenerPorCliente(int idCliente);

        Reservacion BuscarPorId(int idReservacion);

        void Actualizar(Reservacion reservacion);

        void ActualizarEstado(int idReservacion, string estado);

        // Indica si ya existe una reservación activa de la habitación que choque con las fechas
        bool ExisteConflicto(int idHabitacion, DateTime entrada, DateTime salida, int idReservacionExcluir);
    }
}
