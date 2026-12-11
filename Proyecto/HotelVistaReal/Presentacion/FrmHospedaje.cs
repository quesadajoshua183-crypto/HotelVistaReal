using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;
using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmHospedaje : Form
    {
        private HospedajeNegocio negocio = new HospedajeNegocio(new HospedajeDatos(), new ReservacionDatos(), new ServicioDatos(), new DetalleServicioDatos());
        private List<Hospedaje> hospedajes = new List<Hospedaje>();

        private int idHospedajeSeleccionado = 0;
        private string estadoSeleccionado = "";

        public FrmHospedaje()
        {
            InitializeComponent();
        }

        // Configura la tabla y los permisos; los controles ya vienen del diseñador
        private void ConfigurarPantalla()
        {
            Estilo.ConfigurarTabla(dgvHospedajes);
            dgvHospedajes.Columns.Add("Id", "ID");
            dgvHospedajes.Columns.Add("Cliente", "Cliente");
            dgvHospedajes.Columns.Add("Habitacion", "Habitación");
            dgvHospedajes.Columns.Add("CheckIn", "Check-in");
            dgvHospedajes.Columns.Add("CheckOut", "Check-out");
            dgvHospedajes.Columns.Add("Estado", "Estado");
            dgvHospedajes.Columns[0].Visible = false;

            Estilo.ConfigurarTabla(dgvServicios);
            dgvServicios.Columns.Add("Id", "ID");
            dgvServicios.Columns.Add("Servicio", "Servicio");
            dgvServicios.Columns.Add("Cantidad", "Cantidad");
            dgvServicios.Columns.Add("Subtotal", "Subtotal");
            dgvServicios.Columns[0].Visible = false;

            if (!Sesion.PuedeEditar("Hospedaje"))
            {
                btnCheckIn.Enabled = false;
                btnAgregarServicio.Enabled = false;
                btnQuitarServicio.Enabled = false;
                btnCheckOut.Enabled = false;
                btnAnular.Enabled = false;
                lblSoloLectura.Text = "Su rol solo permite consultar los hospedajes.";
            }
        }

        private void FrmHospedaje_Load(object sender, EventArgs e)
        {
            ConfigurarPantalla();
            try
            {
                cboServicio.Items.Clear();
                cboServicio.Items.AddRange(negocio.ListarCatalogoServicios().ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los servicios:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CargarTodo();
        }

        private void CargarTodo()
        {
            try
            {
                cboReservacion.Items.Clear();
                cboReservacion.Items.AddRange(negocio.ListarReservacionesPendientes().ToArray());

                hospedajes = negocio.Listar(cboFiltro.Text == "Activos");
                MostrarHospedajes();
                MostrarServicios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarHospedajes()
        {
            dgvHospedajes.Rows.Clear();

            foreach (Hospedaje h in hospedajes)
            {
                string salida = "-";

                if (h.FechaCheckOut.HasValue)
                {
                    salida = h.FechaCheckOut.Value.ToString("dd/MM/yyyy HH:mm");
                }

                int fila = dgvHospedajes.Rows.Add(h.IdHospedaje, h.NombreCliente, h.NumeroHabitacion, h.FechaCheckIn.ToString("dd/MM/yyyy HH:mm"), salida, h.Estado);

                if (h.Estado == "Activo")
                {
                    dgvHospedajes.Rows[fila].DefaultCellStyle.BackColor = Color.FromArgb(222, 241, 227);
                }
                else
                {
                    dgvHospedajes.Rows[fila].DefaultCellStyle.BackColor = Color.FromArgb(232, 232, 232);
                }
            }

            dgvHospedajes.ClearSelection();
            idHospedajeSeleccionado = 0;
            estadoSeleccionado = "";
            lblInfoCheckOut.Text = "Seleccione un hospedaje activo en la tabla.";
        }

        private void MostrarServicios()
        {
            dgvServicios.Rows.Clear();

            if (idHospedajeSeleccionado == 0)
            {
                lblTotalServicios.Text = "Total en servicios: 0.00";
                return;
            }

            try
            {
                foreach (DetalleServicio d in negocio.ListarServicios(idHospedajeSeleccionado))
                {
                    dgvServicios.Rows.Add(d.IdDetalleServicio, d.NombreServicio, d.Cantidad, d.Subtotal.ToString("N2"));
                }

                lblTotalServicios.Text = "Total en servicios: " + negocio.TotalServicios(idHospedajeSeleccionado).ToString("N2");
                dgvServicios.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los servicios:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTodo();
        }

        private void dgvHospedajes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow fila = dgvHospedajes.Rows[e.RowIndex];
            idHospedajeSeleccionado = Convert.ToInt32(fila.Cells[0].Value);
            estadoSeleccionado = fila.Cells[5].Value.ToString();

            lblInfoCheckOut.Text = fila.Cells[1].Value + " - habitación " + fila.Cells[2].Value + " (" + estadoSeleccionado + ")";
            MostrarServicios();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            Reservacion reservacion = cboReservacion.SelectedItem as Reservacion;

            if (reservacion == null)
            {
                errorProvider.SetError(cboReservacion, "Seleccione una reservación");
                return;
            }

            btnCheckIn.Enabled = false;

            try
            {
                negocio.RegistrarCheckIn(reservacion.IdReservacion);

                MessageBox.Show("Check-in registrado. La habitación " + reservacion.NumeroHabitacion + " quedó Ocupada.", "Hospedaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarTodo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo registrar el check-in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnCheckIn.Enabled = true;
            }
        }

        private void btnAgregarServicio_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            if (idHospedajeSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un hospedaje activo de la tabla", "Servicios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Servicio servicio = cboServicio.SelectedItem as Servicio;

            if (servicio == null)
            {
                errorProvider.SetError(cboServicio, "Seleccione un servicio");
                return;
            }

            btnAgregarServicio.Enabled = false;

            try
            {
                negocio.AgregarServicio(idHospedajeSeleccionado, servicio.IdServicio, Convert.ToInt32(nudCantidad.Value));
                MostrarServicios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo agregar el servicio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnAgregarServicio.Enabled = true;
            }
        }

        private void btnQuitarServicio_Click(object sender, EventArgs e)
        {
            if (idHospedajeSeleccionado == 0 || dgvServicios.CurrentRow == null || dgvServicios.CurrentRow.Index < 0 || dgvServicios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un servicio de la tabla de servicios", "Servicios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnQuitarServicio.Enabled = false;

            try
            {
                int idDetalle = Convert.ToInt32(dgvServicios.SelectedRows[0].Cells[0].Value);
                negocio.QuitarServicio(idDetalle, idHospedajeSeleccionado);
                MostrarServicios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo quitar el servicio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnQuitarServicio.Enabled = true;
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (idHospedajeSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un hospedaje activo de la tabla", "Anular check-in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (estadoSeleccionado != "Activo")
            {
                MessageBox.Show("Solo se puede anular el check-in de un hospedaje activo", "Anular check-in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult respuesta = MessageBox.Show("Se borrará este hospedaje y sus servicios, y la reservación volverá a quedar pendiente.\n\n" + lblInfoCheckOut.Text + "\n\n¿Desea anular el check-in?", "Confirmar anulación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            btnAnular.Enabled = false;

            try
            {
                negocio.AnularCheckIn(idHospedajeSeleccionado);

                MessageBox.Show("Check-in anulado. La reservación quedó pendiente otra vez.", "Hospedaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarTodo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo anular el check-in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnAnular.Enabled = true;
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (idHospedajeSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un hospedaje activo de la tabla", "Check-out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (estadoSeleccionado != "Activo")
            {
                MessageBox.Show("Ese hospedaje ya fue finalizado", "Check-out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Registrar la salida de este huésped?\n\n" + lblInfoCheckOut.Text, "Confirmar check-out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            btnCheckOut.Enabled = false;

            try
            {
                negocio.RegistrarCheckOut(idHospedajeSeleccionado);

                MessageBox.Show("Check-out registrado. La habitación pasó a Limpieza y la factura se genera en el módulo de Facturación.", "Hospedaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarTodo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo registrar el check-out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnCheckOut.Enabled = true;
            }
        }
    }
}
