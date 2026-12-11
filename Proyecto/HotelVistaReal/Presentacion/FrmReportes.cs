using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;
using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmReportes : Form
    {
        private FacturaNegocio negocio = new FacturaNegocio(new FacturaDatos(), new HospedajeDatos(), new DetalleServicioDatos(), new HabitacionDatos());
        private List<Factura> facturasMostradas = new List<Factura>();

        public FrmReportes()
        {
            InitializeComponent();
        }

        // Configura la tabla y los permisos; los controles ya vienen del diseñador
        private void ConfigurarPantalla()
        {
            Estilo.ConfigurarTabla(dgvFacturas);
            dgvFacturas.Columns.Add("Id", "No.");
            dgvFacturas.Columns.Add("Fecha", "Fecha");
            dgvFacturas.Columns.Add("Cliente", "Cliente");
            dgvFacturas.Columns.Add("Habitacion", "Hab.");
            dgvFacturas.Columns.Add("Subtotal", "Subtotal");
            dgvFacturas.Columns.Add("Descuento", "Descuento");
            dgvFacturas.Columns.Add("Impuesto", "Impuesto");
            dgvFacturas.Columns.Add("Total", "Total");

            // Rango inicial: desde el 1 de enero hasta hoy
            dtpDesde.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpHasta.Value = DateTime.Today;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            ConfigurarPantalla();
            GenerarReporte();
        }

        private void GenerarReporte()
        {
            try
            {
                facturasMostradas = negocio.ListarPorFechas(dtpDesde.Value, dtpHasta.Value);
                dgvFacturas.Rows.Clear();

                foreach (Factura f in facturasMostradas)
                {
                    dgvFacturas.Rows.Add(f.IdFactura, f.FechaFactura.ToString("dd/MM/yyyy"), f.NombreCliente, f.NumeroHabitacion,
                                         f.Subtotal.ToString("N2"), f.Descuento.ToString("N2"), f.Impuesto.ToString("N2"), f.Total.ToString("N2"));
                }

                lblResumen.Text = "Facturas: " + facturasMostradas.Count +
                                  "     Descuentos: " + facturasMostradas.Sum(f => f.Descuento).ToString("N2") +
                                  "     Impuestos: " + facturasMostradas.Sum(f => f.Impuesto).ToString("N2") +
                                  "     Total facturado: " + facturasMostradas.Sum(f => f.Total).ToString("N2");

                dgvFacturas.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo generar el reporte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            GenerarReporte();
        }

        private bool HayDatos()
        {
            if (facturasMostradas.Count == 0)
            {
                MessageBox.Show("No hay facturas en ese rango de fechas para exportar", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            return true;
        }

        private void AbrirArchivo(string ruta)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(ruta) { UseShellExecute = true });
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (!HayDatos())
            {
                return;
            }

            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Filter = "Libro de Excel (*.xlsx)|*.xlsx";
            dialogo.FileName = "Reporte_Facturacion.xlsx";

            if (dialogo.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                GeneradorReportes.GenerarReporteFacturasExcel(facturasMostradas, dialogo.FileName);
                AbrirArchivo(dialogo.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo crear el archivo de Excel:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (!HayDatos())
            {
                return;
            }

            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Filter = "Archivo PDF (*.pdf)|*.pdf";
            dialogo.FileName = "Reporte_Facturacion.pdf";

            if (dialogo.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                GeneradorReportes.GenerarReporteFacturasPdf(facturasMostradas, dtpDesde.Value, dtpHasta.Value, dialogo.FileName);
                AbrirArchivo(dialogo.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo crear el PDF:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Guarda las habitaciones en un archivo JSON y lo vuelve a leer para comprobarlo
        private void btnRespaldo_Click(object sender, EventArgs e)
        {
            try
            {
                RespaldoJson respaldo = new RespaldoJson();
                List<Habitacion> habitaciones = new HabitacionNegocio(new HabitacionDatos()).ListarHabitaciones();

                respaldo.Exportar(habitaciones);
                int guardadas = respaldo.Leer().Count;

                MessageBox.Show("Se respaldaron " + guardadas + " habitaciones en:\n" + respaldo.ObtenerRuta(), "Respaldo JSON", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo crear el respaldo:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
