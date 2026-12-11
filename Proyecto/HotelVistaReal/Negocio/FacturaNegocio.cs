using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;

namespace HotelVistaReal.Negocio
{
    public class FacturaNegocio
    {
        private iFacturaDatos datos;
        private iHospedajeDatos hospedajeDatos;
        private iDetalleServicioDatos detalleDatos;
        private iHabitacionDatos habitacionDatos;

        public FacturaNegocio(iFacturaDatos datos, iHospedajeDatos hospedajeDatos, iDetalleServicioDatos detalleDatos, iHabitacionDatos habitacionDatos)
        {
            this.datos = datos;
            this.hospedajeDatos = hospedajeDatos;
            this.detalleDatos = detalleDatos;
            this.habitacionDatos = habitacionDatos;
        }

        // Calcula cuánto se cobraría por un hospedaje finalizado, sin guardar nada (vista previa)
        public ResumenFactura CalcularResumen(int idHospedaje, decimal descuento)
        {
            Hospedaje hospedaje = hospedajeDatos.BuscarPorId(idHospedaje);

            if (hospedaje == null)
            {
                throw new Exception("Debe seleccionar un hospedaje");
            }

            if (hospedaje.Estado != "Finalizado" || !hospedaje.FechaCheckOut.HasValue)
            {
                throw new Exception("Solo se puede facturar un hospedaje con check-out realizado");
            }

            Habitacion habitacion = habitacionDatos.BuscarPorId(hospedaje.IdHabitacion);

            int noches = (hospedaje.FechaCheckOut.Value.Date - hospedaje.FechaCheckIn.Date).Days;

            if (noches < 1)
            {
                noches = 1;
            }

            ResumenFactura resumen = new ResumenFactura();
            resumen.NombreCliente = hospedaje.NombreCliente;
            resumen.NumeroHabitacion = hospedaje.NumeroHabitacion;
            resumen.FechaCheckIn = hospedaje.FechaCheckIn;
            resumen.FechaCheckOut = hospedaje.FechaCheckOut;
            resumen.Noches = noches;
            // El cálculo por noche es polimórfico: la Suite cobra 15% más
            resumen.TarifaNoche = habitacion.CalcularTarifaNoche();
            resumen.CargoHabitacion = noches * resumen.TarifaNoche;
            resumen.Servicios = detalleDatos.ObtenerPorHospedaje(idHospedaje);
            resumen.TotalServicios = detalleDatos.ObtenerTotalPorHospedaje(idHospedaje);

            decimal subtotal = resumen.CargoHabitacion + resumen.TotalServicios;

            if (descuento < 0 || descuento > subtotal)
            {
                throw new Exception("El descuento no puede ser negativo ni mayor que el subtotal (" + subtotal.ToString("N2") + ")");
            }

            Factura factura = new Factura();
            factura.IdHospedaje = idHospedaje;
            factura.CalcularTotales(subtotal, descuento, Configuracion.Obtener().Impuesto);
            resumen.Factura = factura;

            return resumen;
        }

        public int Generar(int idHospedaje, decimal descuento)
        {
            if (datos.BuscarPorHospedaje(idHospedaje) != null)
            {
                throw new Exception("Este hospedaje ya tiene una factura");
            }

            ResumenFactura resumen = CalcularResumen(idHospedaje, descuento);
            return datos.Insertar(resumen.Factura);
        }

        // Arma el detalle de una factura ya guardada, respetando los montos que quedaron registrados
        public ResumenFactura ObtenerResumenDeFactura(Factura factura)
        {
            Hospedaje hospedaje = hospedajeDatos.BuscarPorId(factura.IdHospedaje);

            ResumenFactura resumen = new ResumenFactura();
            resumen.Factura = factura;
            resumen.NombreCliente = factura.NombreCliente;
            resumen.NumeroHabitacion = factura.NumeroHabitacion;
            resumen.Servicios = detalleDatos.ObtenerPorHospedaje(factura.IdHospedaje);
            resumen.TotalServicios = resumen.Servicios.Sum(s => s.Subtotal);
            resumen.CargoHabitacion = factura.Subtotal - resumen.TotalServicios;

            if (hospedaje != null)
            {
                resumen.FechaCheckIn = hospedaje.FechaCheckIn;
                resumen.FechaCheckOut = hospedaje.FechaCheckOut;

                if (hospedaje.FechaCheckOut.HasValue)
                {
                    resumen.Noches = (hospedaje.FechaCheckOut.Value.Date - hospedaje.FechaCheckIn.Date).Days;
                }
            }

            if (resumen.Noches < 1)
            {
                resumen.Noches = 1;
            }

            resumen.TarifaNoche = resumen.CargoHabitacion / resumen.Noches;
            return resumen;
        }

        public List<Factura> Listar()
        {
            return datos.ObtenerTodas();
        }

        // Facturas dentro de un rango de fechas, con LINQ
        public List<Factura> ListarPorFechas(DateTime desde, DateTime hasta)
        {
            if (hasta.Date < desde.Date)
            {
                throw new Exception("La fecha final no puede ser anterior a la inicial");
            }

            return datos.ObtenerTodas()
                        .Where(f => f.FechaFactura.Date >= desde.Date && f.FechaFactura.Date <= hasta.Date)
                        .OrderBy(f => f.FechaFactura)
                        .ToList();
        }

        // Hospedajes finalizados que todavía no tienen factura
        public List<Hospedaje> ListarHospedajesPorFacturar()
        {
            List<int> facturados = datos.ObtenerTodas().Select(f => f.IdHospedaje).ToList();

            return hospedajeDatos.ObtenerTodos()
                                 .Where(h => h.Estado == "Finalizado" && !facturados.Contains(h.IdHospedaje))
                                 .ToList();
        }
    }
}
