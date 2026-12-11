using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;

namespace HotelVistaReal.Negocio
{
    // Datos para el dashboard: indicadores y valores de los gráficos
    public class DashboardNegocio
    {
        private iFacturaDatos facturaDatos = new FacturaDatos();
        private iReservacionDatos reservacionDatos = new ReservacionDatos();
        private iHospedajeDatos hospedajeDatos = new HospedajeDatos();
        private HabitacionNegocio habitacionNegocio = new HabitacionNegocio(new HabitacionDatos());

        public Dictionary<string, int> HabitacionesPorEstado()
        {
            return habitacionNegocio.ContarPorEstado();
        }

        public int TotalHabitaciones()
        {
            return habitacionNegocio.ListarHabitaciones().Count;
        }

        public int ReservacionesActivas()
        {
            return reservacionDatos.ObtenerTodas().Count(r => r.Estado == "Activa");
        }

        public int HospedajesActivos()
        {
            return hospedajeDatos.ObtenerActivos().Count;
        }

        public decimal IngresosDelMes()
        {
            DateTime hoy = DateTime.Today;

            return facturaDatos.ObtenerTodas()
                               .Where(f => f.FechaFactura.Year == hoy.Year && f.FechaFactura.Month == hoy.Month)
                               .Sum(f => f.Total);
        }

        // Ingresos de los últimos meses (el mes actual y los anteriores)
        public List<KeyValuePair<string, decimal>> IngresosPorMes(int meses)
        {
            DateTime inicio = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(meses - 1));
            List<Factura> facturas = facturaDatos.ObtenerTodas().Where(f => f.FechaFactura >= inicio).ToList();
            List<KeyValuePair<string, decimal>> resultado = new List<KeyValuePair<string, decimal>>();

            for (int i = 0; i < meses; i++)
            {
                DateTime mes = inicio.AddMonths(i);
                decimal total = facturas.Where(f => f.FechaFactura.Year == mes.Year && f.FechaFactura.Month == mes.Month).Sum(f => f.Total);
                resultado.Add(new KeyValuePair<string, decimal>(mes.ToString("MMM yy"), total));
            }

            return resultado;
        }
    }
}
