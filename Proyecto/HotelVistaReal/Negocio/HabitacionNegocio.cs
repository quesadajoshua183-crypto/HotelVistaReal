using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;

namespace HotelVistaReal.Negocio
{
    public class HabitacionNegocio
    {
        private iHabitacionDatos datos;

        private List<string> tiposValidos = new List<string> { "Sencilla", "Doble", "Familiar", "Suite" };

        private List<string> estadosValidos = new List<string> { "Disponible", "Reservada", "Ocupada", "Limpieza", "Mantenimiento" };

        public HabitacionNegocio(iHabitacionDatos datos)
        {
            this.datos = datos;
        }

        public void RegistrarHabitacion(int numero, string tipo, int capacidad, decimal tarifa)
        {
            if (!tiposValidos.Contains(tipo))
            {
                throw new Exception("Tipo de habitación inválido. Use: Sencilla, Doble, Familiar o Suite");
            }

            if (datos.BuscarPorNumero(numero) != null)
            {
                throw new Exception("Ya existe una habitación con ese número");
            }

            Habitacion habitacion;

            habitacion = HabitacionFactory.Crear(0, numero, tipo, capacidad, tarifa, "Disponible");

            datos.Insertar(habitacion);
        }

        public List<Habitacion> ListarHabitaciones()
        {
            return datos.ObtenerTodas();
        }

        public Habitacion BuscarHabitacion(int numero)
        {
            return datos.BuscarPorNumero(numero);
        }

        public void CambiarTarifa(int numero, decimal nuevaTarifa)
        {
            if (nuevaTarifa <= 0)
            {
                throw new Exception("La tarifa debe ser mayor que cero");
            }

            Habitacion habitacion = datos.BuscarPorNumero(numero);

            if (habitacion == null)
            {
                throw new Exception("No existe una habitación con ese número");
            }

            habitacion.Tarifa = nuevaTarifa;
            datos.Actualizar(habitacion);
        }

        public void CambiarEstado(int numero, string nuevoEstado)
        {
            if (!estadosValidos.Contains(nuevoEstado))
            {
                throw new Exception("Estado inválido. Use: Disponible, Reservada, Ocupada, Limpieza o Mantenimiento");
            }

            Habitacion habitacion = datos.BuscarPorNumero(numero);

            if (habitacion == null)
            {
                throw new Exception("No existe una habitación con ese número");
            }

            habitacion.Estado = nuevoEstado;
            datos.Actualizar(habitacion);
        }

        // Cuando termina la limpieza, la habitación vuelve a quedar disponible
        public void MarcarDisponible(int numero)
        {
            Habitacion habitacion = datos.BuscarPorNumero(numero);

            if (habitacion == null)
            {
                throw new Exception("No existe una habitación con ese número");
            }

            if (habitacion.Estado != "Limpieza")
            {
                throw new Exception("Solo una habitación en Limpieza se puede marcar como disponible");
            }

            CambiarEstado(numero, "Disponible");
        }

        public void ModificarHabitacion(int idHabitacion, int numero, string tipo, int capacidad, decimal tarifa, string estado)
        {
            if (!tiposValidos.Contains(tipo))
            {
                throw new Exception("Tipo de habitación inválido. Use: Sencilla, Doble, Familiar o Suite");
            }

            if (!estadosValidos.Contains(estado))
            {
                throw new Exception("Estado de habitación inválido");
            }

            Habitacion otra = datos.BuscarPorNumero(numero);

            if (otra != null && otra.IdHabitacion != idHabitacion)
            {
                throw new Exception("Ya existe otra habitación con ese número");
            }

            Habitacion habitacion;

            habitacion = HabitacionFactory.Crear(idHabitacion, numero, tipo, capacidad, tarifa, estado);

            datos.Actualizar(habitacion);
        }

        // Filtra una lista de habitaciones por estado con LINQ ("Todos" devuelve la lista completa)
        public List<Habitacion> FiltrarPorEstado(List<Habitacion> lista, string estado)
        {
            if (estado == "Todos")
            {
                return lista;
            }

            return lista.Where(h => h.Estado == estado).ToList();
        }

        public void EliminarHabitacion(int numero)
        {
            Habitacion habitacion = datos.BuscarPorNumero(numero);

            if (habitacion == null)
            {
                throw new Exception("No existe una habitación con ese número");
            }

            try
            {
                datos.Eliminar(habitacion.IdHabitacion);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                throw new Exception("No se puede eliminar la habitación porque tiene reservaciones registradas");
            }
        }

        /* Consultas con LINQ */

        public List<Habitacion> ListarDisponibles()
        {
            return datos.ObtenerTodas().Where(h => h.Estado == "Disponible").ToList();
        }

        public List<Habitacion> ListarPorTarifaDescendente()
        {
            return datos.ObtenerTodas().OrderByDescending(h => h.Tarifa).ToList();
        }

        public List<Habitacion> ListarPorCapacidad(int capacidadMinima)
        {
            return datos.ObtenerTodas().Where(h => h.Capacidad >= capacidadMinima).OrderBy(h => h.NumeroHabitacion).ToList();
        }

        /* Diccionario: cantidad de habitaciones por estado */

        public Dictionary<string, int> ContarPorEstado()
        {
            Dictionary<string, int> conteo = new Dictionary<string, int>();

            foreach (Habitacion habitacion in datos.ObtenerTodas())
            {
                if (conteo.ContainsKey(habitacion.Estado))
                {
                    conteo[habitacion.Estado] = conteo[habitacion.Estado] + 1;
                }
                else
                {
                    conteo[habitacion.Estado] = 1;
                }
            }

            return conteo;
        }
    }
}