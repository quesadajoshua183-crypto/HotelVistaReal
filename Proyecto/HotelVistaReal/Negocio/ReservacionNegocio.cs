using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;

namespace HotelVistaReal.Negocio
{
    public class ReservacionNegocio
    {
        private iReservacionDatos datos;
        private iHabitacionDatos habitacionDatos;
        private iClienteDatos clienteDatos;
        private iHospedajeDatos hospedajeDatos;

        public ReservacionNegocio(iReservacionDatos datos, iHabitacionDatos habitacionDatos, iClienteDatos clienteDatos, iHospedajeDatos hospedajeDatos)
        {
            this.datos = datos;
            this.habitacionDatos = habitacionDatos;
            this.clienteDatos = clienteDatos;
            this.hospedajeDatos = hospedajeDatos;
        }

        public int Crear(int idCliente, int idHabitacion, DateTime entrada, DateTime salida, int huespedes)
        {
            if (clienteDatos.BuscarPorId(idCliente) == null)
            {
                throw new Exception("Debe seleccionar un cliente válido");
            }

            Habitacion habitacion = habitacionDatos.BuscarPorId(idHabitacion);

            if (habitacion == null)
            {
                throw new Exception("Debe seleccionar una habitación válida");
            }

            ValidarFechas(entrada, salida);
            ValidarHabitacion(habitacion, huespedes);

            if (datos.ExisteConflicto(idHabitacion, entrada.Date, salida.Date, 0))
            {
                throw new Exception("La habitación ya está reservada en esas fechas");
            }

            Reservacion reservacion = new Reservacion();
            reservacion.IdCliente = idCliente;
            reservacion.IdHabitacion = idHabitacion;
            reservacion.FechaEntrada = entrada.Date;
            reservacion.FechaSalida = salida.Date;
            reservacion.CantidadHuespedes = huespedes;
            reservacion.Estado = "Activa";

            return datos.Insertar(reservacion);
        }

        // Cambia las fechas y la cantidad de huéspedes de una reservación activa
        public void Modificar(int idReservacion, DateTime entrada, DateTime salida, int huespedes)
        {
            Reservacion reservacion = datos.BuscarPorId(idReservacion);

            if (reservacion == null)
            {
                throw new Exception("No se encontró la reservación");
            }

            if (reservacion.Estado != "Activa")
            {
                throw new Exception("Solo se pueden modificar reservaciones activas");
            }

            if (hospedajeDatos.BuscarPorReservacion(idReservacion) != null)
            {
                throw new Exception("La reservación ya tiene check-in y no se puede modificar");
            }

            ValidarFechas(entrada, salida);

            Habitacion habitacion = habitacionDatos.BuscarPorId(reservacion.IdHabitacion);
            ValidarHabitacion(habitacion, huespedes);

            if (datos.ExisteConflicto(reservacion.IdHabitacion, entrada.Date, salida.Date, idReservacion))
            {
                throw new Exception("La habitación ya está reservada en esas fechas");
            }

            reservacion.FechaEntrada = entrada.Date;
            reservacion.FechaSalida = salida.Date;
            reservacion.CantidadHuespedes = huespedes;
            datos.Actualizar(reservacion);
        }

        public void Cancelar(int idReservacion)
        {
            Reservacion reservacion = datos.BuscarPorId(idReservacion);

            if (reservacion == null)
            {
                throw new Exception("No se encontró la reservación");
            }

            if (reservacion.Estado != "Activa")
            {
                throw new Exception("Solo se pueden cancelar reservaciones activas");
            }

            if (hospedajeDatos.BuscarPorReservacion(idReservacion) != null)
            {
                throw new Exception("La reservación ya tiene check-in y no se puede cancelar");
            }

            datos.ActualizarEstado(idReservacion, "Cancelada");
        }

        public List<Reservacion> Listar()
        {
            return datos.ObtenerTodas();
        }

        // Filtro con LINQ ("Todas" devuelve la lista completa)
        public List<Reservacion> FiltrarPorEstado(List<Reservacion> lista, string estado)
        {
            if (estado == "Todas")
            {
                return lista;
            }

            return lista.Where(r => r.Estado == estado).ToList();
        }

        // Habitaciones libres en las fechas pedidas y con capacidad suficiente
        public List<Habitacion> ListarHabitacionesDisponibles(DateTime entrada, DateTime salida, int huespedes)
        {
            ValidarFechas(entrada, salida);

            if (huespedes < 1)
            {
                throw new Exception("Debe haber al menos un huésped");
            }

            return habitacionDatos.ObtenerDisponiblesEntre(entrada.Date, salida.Date)
                                  .Where(h => h.Capacidad >= huespedes && h.Estado != "Mantenimiento")
                                  .OrderBy(h => h.NumeroHabitacion)
                                  .ToList();
        }

        public decimal CalcularCostoEstimado(Habitacion habitacion, DateTime entrada, DateTime salida)
        {
            int noches = (salida.Date - entrada.Date).Days;

            if (noches < 0)
            {
                noches = 0;
            }

            return noches * habitacion.CalcularTarifaNoche();
        }

        private void ValidarFechas(DateTime entrada, DateTime salida)
        {
            if (entrada.Date < DateTime.Today)
            {
                throw new Exception("La fecha de entrada no puede ser anterior a hoy");
            }

            if (salida.Date <= entrada.Date)
            {
                throw new Exception("La fecha de salida debe ser posterior a la fecha de entrada");
            }

            if ((salida.Date - entrada.Date).Days > 30)
            {
                throw new Exception("No se permiten reservaciones de más de 30 noches");
            }
        }

        private void ValidarHabitacion(Habitacion habitacion, int huespedes)
        {
            if (huespedes < 1)
            {
                throw new Exception("Debe haber al menos un huésped");
            }

            if (huespedes > habitacion.Capacidad)
            {
                throw new Exception("La habitación " + habitacion.NumeroHabitacion + " solo admite " + habitacion.Capacidad + " huéspedes");
            }

            if (habitacion.Estado == "Mantenimiento")
            {
                throw new Exception("La habitación " + habitacion.NumeroHabitacion + " está en mantenimiento");
            }
        }
    }
}
