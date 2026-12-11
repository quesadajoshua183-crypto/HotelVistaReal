using HotelVistaReal.Entidades;

namespace HotelVistaReal.Datos
{
    public interface iHospedajeDatos
    {
        // Registra el check-in y devuelve el Id del hospedaje creado
        int Insertar(Hospedaje hospedaje);

        void RegistrarCheckOut(int idHospedaje, DateTime fechaCheckOut);

        // Check-in con transacción: crea el hospedaje y deja la habitación Ocupada (todo o nada)
        int CheckInConTransaccion(int idReservacion, int idHabitacion, DateTime fechaCheckIn);

        // Anula un check-in: borra el hospedaje activo (y sus servicios) y deja la habitación como Reservada
        void AnularCheckInConTransaccion(int idHospedaje, int idHabitacion);

        // Check-out con transacción: finaliza el hospedaje, completa la reservación y deja la habitación en Limpieza
        void CheckOutConTransaccion(int idHospedaje, int idReservacion, int idHabitacion, DateTime fechaCheckOut);

        List<Hospedaje> ObtenerTodos();

        List<Hospedaje> ObtenerActivos();

        Hospedaje BuscarPorId(int idHospedaje);

        Hospedaje BuscarPorReservacion(int idReservacion);
    }
}
