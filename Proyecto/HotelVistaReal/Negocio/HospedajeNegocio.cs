using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;

namespace HotelVistaReal.Negocio
{
    public class HospedajeNegocio
    {
        private iHospedajeDatos datos;
        private iReservacionDatos reservacionDatos;
        private iServicioDatos servicioDatos;
        private iDetalleServicioDatos detalleDatos;

        public HospedajeNegocio(iHospedajeDatos datos, iReservacionDatos reservacionDatos, iServicioDatos servicioDatos, iDetalleServicioDatos detalleDatos)
        {
            this.datos = datos;
            this.reservacionDatos = reservacionDatos;
            this.servicioDatos = servicioDatos;
            this.detalleDatos = detalleDatos;
        }

        public int RegistrarCheckIn(int idReservacion)
        {
            Reservacion reservacion = reservacionDatos.BuscarPorId(idReservacion);

            if (reservacion == null)
            {
                throw new Exception("Debe seleccionar una reservación");
            }

            if (reservacion.Estado != "Activa")
            {
                throw new Exception("Solo se puede hacer check-in de reservaciones activas");
            }

            if (datos.BuscarPorReservacion(idReservacion) != null)
            {
                throw new Exception("Esta reservación ya tiene check-in");
            }

            if (reservacion.FechaEntrada.Date > DateTime.Today)
            {
                throw new Exception("El check-in no se puede hacer antes de la fecha de entrada (" + reservacion.FechaEntrada.ToString("dd/MM/yyyy") + ")");
            }

            // La habitación no puede estar ocupada todavía por otro huésped
            if (datos.ObtenerActivos().Any(h => h.IdHabitacion == reservacion.IdHabitacion))
            {
                throw new Exception("La habitación " + reservacion.NumeroHabitacion + " todavía está ocupada por otro huésped");
            }

            return datos.CheckInConTransaccion(idReservacion, reservacion.IdHabitacion, DateTime.Now);
        }

        // Deshace un check-in hecho por error: la reservación vuelve a quedar pendiente
        public void AnularCheckIn(int idHospedaje)
        {
            Hospedaje hospedaje = datos.BuscarPorId(idHospedaje);

            if (hospedaje == null || hospedaje.Estado != "Activo")
            {
                throw new Exception("Solo se puede anular el check-in de un hospedaje activo");
            }

            datos.AnularCheckInConTransaccion(idHospedaje, hospedaje.IdHabitacion);
        }

        public void RegistrarCheckOut(int idHospedaje)
        {
            Hospedaje hospedaje = datos.BuscarPorId(idHospedaje);

            if (hospedaje == null)
            {
                throw new Exception("Debe seleccionar un hospedaje");
            }

            if (hospedaje.Estado != "Activo")
            {
                throw new Exception("Este hospedaje ya fue finalizado");
            }

            datos.CheckOutConTransaccion(idHospedaje, hospedaje.IdReservacion, hospedaje.IdHabitacion, DateTime.Now);
        }

        public void AgregarServicio(int idHospedaje, int idServicio, int cantidad)
        {
            Hospedaje hospedaje = datos.BuscarPorId(idHospedaje);

            if (hospedaje == null || hospedaje.Estado != "Activo")
            {
                throw new Exception("Solo se pueden agregar servicios a un hospedaje activo");
            }

            if (cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor que cero");
            }

            Servicio servicio = servicioDatos.BuscarPorId(idServicio);

            if (servicio == null)
            {
                throw new Exception("Debe seleccionar un servicio");
            }

            DetalleServicio detalle = new DetalleServicio();
            detalle.IdHospedaje = idHospedaje;
            detalle.IdServicio = idServicio;
            detalle.Cantidad = cantidad;
            detalle.Subtotal = servicio.Precio * cantidad;
            detalleDatos.Insertar(detalle);
        }

        public void QuitarServicio(int idDetalleServicio, int idHospedaje)
        {
            Hospedaje hospedaje = datos.BuscarPorId(idHospedaje);

            if (hospedaje == null || hospedaje.Estado != "Activo")
            {
                throw new Exception("Solo se pueden quitar servicios de un hospedaje activo");
            }

            detalleDatos.Eliminar(idDetalleServicio);
        }

        public List<DetalleServicio> ListarServicios(int idHospedaje)
        {
            return detalleDatos.ObtenerPorHospedaje(idHospedaje);
        }

        public decimal TotalServicios(int idHospedaje)
        {
            return detalleDatos.ObtenerTotalPorHospedaje(idHospedaje);
        }

        public List<Servicio> ListarCatalogoServicios()
        {
            return servicioDatos.ObtenerTodos();
        }

        public List<Hospedaje> Listar(bool soloActivos)
        {
            if (soloActivos)
            {
                return datos.ObtenerActivos();
            }

            return datos.ObtenerTodos();
        }

        // Reservaciones activas que todavía no tienen check-in (con LINQ)
        public List<Reservacion> ListarReservacionesPendientes()
        {
            List<int> conHospedaje = datos.ObtenerTodos().Select(h => h.IdReservacion).ToList();

            return reservacionDatos.ObtenerTodas()
                                   .Where(r => r.Estado == "Activa" && !conHospedaje.Contains(r.IdReservacion))
                                   .OrderBy(r => r.FechaEntrada)
                                   .ToList();
        }
    }
}
