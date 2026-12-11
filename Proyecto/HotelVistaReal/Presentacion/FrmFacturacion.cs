using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;
using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmFacturacion : Form
    {
        private FacturaNegocio negocio = new FacturaNegocio(new FacturaDatos(), new HospedajeDatos(), new DetalleServicioDatos(), new HabitacionDatos());
        private List<Factura> facturas = new List<Factura>();

        public FrmFacturacion()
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

            if (!Sesion.PuedeEditar("Facturacion"))
            {
                btnGenerar.Enabled = false;
                lblSoloLectura.Text = "Su rol solo permite consultar las facturas.";
            }
        }

        private void FrmFacturacion_Load(object sender, EventArgs e)
        {
            ConfigurarPantalla();
            CargarTodo();
        }

        private void CargarTodo()
        {
            try
            {
                cboHospedaje.Items.Clear();
                cboHospedaje.Items.AddRange(negocio.ListarHospedajesPorFacturar().ToArray());
                lblResumen.Text = "";
                txtDescuento.Text = "0";

                facturas = negocio.Listar();
                dgvFacturas.Rows.Clear();

                foreach (Factura f in facturas.OrderByDescending(x => x.FechaFactura))
                {
                    dgvFacturas.Rows.Add(f.IdFactura, f.FechaFactura.ToString("dd/MM/yyyy"), f.NombreCliente, f.NumeroHabitacion,
                                         f.Subtotal.ToString("N2"), f.Descuento.ToString("N2"), f.Impuesto.ToString("N2"), f.Total.ToString("N2"));
                }

                lblTotal.Text = "Facturas: " + facturas.Count + "     Total facturado: " + facturas.Sum(x => x.Total).ToString("N2");
                dgvFacturas.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las facturas:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal LeerDescuento()
        {
            decimal descuento;

            if (txtDescuento.Text.Trim() == "")
            {
                return 0;
            }

            if (!decimal.TryParse(txtDescuento.Text.Trim(), out descuento))
            {
                throw new Exception("El descuento debe ser un número");
            }

            return descuento;
        }

        // Muestra cuánto se va a cobrar antes de generar la factura
        private void ActualizarVistaPrevia(object sender, EventArgs e)
        {
            errorProvider.Clear();
            Hospedaje hospedaje = cboHospedaje.SelectedItem as Hospedaje;

            if (hospedaje == null)
            {
                lblResumen.Text = "";
                return;
            }

            try
            {
                ResumenFactura resumen = negocio.CalcularResumen(hospedaje.IdHospedaje, LeerDescuento());
                Factura f = resumen.Factura;

                lblResumen.ForeColor = Color.FromArgb(40, 40, 40);
                lblResumen.Text = "Cliente:    " + resumen.NombreCliente + "\n" +
                                  "Habitación: " + resumen.NumeroHabitacion + "\n" +
                                  "Noches:     " + resumen.Noches + " x " + resumen.TarifaNoche.ToString("N2") + "\n" +
                                  "Hospedaje:  " + resumen.CargoHabitacion.ToString("N2") + "\n" +
                                  "Servicios:  " + resumen.TotalServicios.ToString("N2") + "\n" +
                                  "Subtotal:   " + f.Subtotal.ToString("N2") + "\n" +
                                  "Descuento:  " + f.Descuento.ToString("N2") + "\n" +
                                  "Impuesto:   " + f.Impuesto.ToString("N2") + "\n" +
                                  "TOTAL:      " + f.Total.ToString("N2");
            }
            catch (Exception ex)
            {
                lblResumen.ForeColor = Estilo.Peligro;
                lblResumen.Text = Estilo.TextoError(ex);
            }
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            Hospedaje hospedaje = cboHospedaje.SelectedItem as Hospedaje;

            if (hospedaje == null)
            {
                errorProvider.SetError(cboHospedaje, "Seleccione un hospedaje");
                return;
            }

            btnGenerar.Enabled = false;

            try
            {
                int idFactura = negocio.Generar(hospedaje.IdHospedaje, LeerDescuento());

                DialogResult respuesta = MessageBox.Show("Factura No. " + idFactura + " generada correctamente.\n\n¿Desea exportarla a PDF ahora?", "Facturación", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                CargarTodo();

                if (respuesta == DialogResult.Yes)
                {
                    Factura generada = facturas.FirstOrDefault(f => f.IdFactura == idFactura);

                    if (generada != null)
                    {
                        ExportarPdf(generada);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo generar la factura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnGenerar.Enabled = true;
            }
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una factura de la tabla", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idFactura = Convert.ToInt32(dgvFacturas.SelectedRows[0].Cells[0].Value);
            Factura factura = facturas.FirstOrDefault(f => f.IdFactura == idFactura);

            if (factura != null)
            {
                ExportarPdf(factura);
            }
        }

        private void ExportarPdf(Factura factura)
        {
            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Filter = "Archivo PDF (*.pdf)|*.pdf";
            dialogo.FileName = "Factura_" + factura.IdFactura + ".pdf";

            if (dialogo.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                ResumenFactura resumen = negocio.ObtenerResumenDeFactura(factura);
                GeneradorReportes.GenerarFacturaPdf(resumen, dialogo.FileName);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialogo.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo crear el PDF:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
