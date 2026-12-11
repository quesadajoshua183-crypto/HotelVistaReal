using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;
using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmReservaciones : Form
    {
        private ReservacionNegocio negocio = new ReservacionNegocio(new ReservacionDatos(), new HabitacionDatos(), new ClienteDatos(), new HospedajeDatos());
        private ClienteNegocio clienteNegocio = new ClienteNegocio(new ClienteDatos());
        private List<Reservacion> reservaciones = new List<Reservacion>();
        private List<Cliente> clientes = new List<Cliente>();

        private int idSeleccionado = 0;
        private bool cargando = false;

        public FrmReservaciones()
        {
            InitializeComponent();
        }

        // Configura la tabla y los permisos; los controles ya vienen del diseñador
        private void ConfigurarPantalla()
        {
            Estilo.ConfigurarTabla(dgvReservaciones);
            dgvReservaciones.Columns.Add("Id", "ID");
            dgvReservaciones.Columns.Add("Cliente", "Cliente");
            dgvReservaciones.Columns.Add("Habitacion", "Habitación");
            dgvReservaciones.Columns.Add("Entrada", "Entrada");
            dgvReservaciones.Columns.Add("Salida", "Salida");
            dgvReservaciones.Columns.Add("Noches", "Noches");
            dgvReservaciones.Columns.Add("Huespedes", "Huéspedes");
            dgvReservaciones.Columns.Add("Estado", "Estado");
            dgvReservaciones.Columns[0].Visible = false;

            // Fechas iniciales: hoy y mañana
            cargando = true;
            dtpEntrada.Value = DateTime.Today;
            dtpSalida.Value = DateTime.Today.AddDays(1);
            cargando = false;

            if (!Sesion.PuedeEditar("Reservaciones"))
            {
                btnReservar.Enabled = false;
                btnModificar.Enabled = false;
                btnCancelar.Enabled = false;
                lblSoloLectura.Text = "Su rol solo permite consultar las reservaciones.";
            }
        }

        private void FrmReservaciones_Load(object sender, EventArgs e)
        {
            ConfigurarPantalla();
            try
            {
                clientes = clienteNegocio.Listar();
                cboCliente.Items.Clear();
                cboCliente.Items.AddRange(clientes.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los clientes:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CargarReservaciones();
        }

        private void CargarReservaciones()
        {
            try
            {
                reservaciones = negocio.Listar();
                MostrarReservaciones(negocio.FiltrarPorEstado(reservaciones, cboFiltro.Text));
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las reservaciones:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarReservaciones(List<Reservacion> lista)
        {
            dgvReservaciones.Rows.Clear();

            foreach (Reservacion r in lista)
            {
                int fila = dgvReservaciones.Rows.Add(r.IdReservacion, r.NombreCliente, r.NumeroHabitacion, r.FechaEntrada.ToString("dd/MM/yyyy"),
                                                     r.FechaSalida.ToString("dd/MM/yyyy"), r.Noches, r.CantidadHuespedes, r.Estado);

                if (r.Estado == "Activa")
                {
                    dgvReservaciones.Rows[fila].DefaultCellStyle.BackColor = Color.FromArgb(222, 241, 227);
                }
                else if (r.Estado == "Cancelada")
                {
                    dgvReservaciones.Rows[fila].DefaultCellStyle.BackColor = Color.FromArgb(232, 232, 232);
                }
                else
                {
                    dgvReservaciones.Rows[fila].DefaultCellStyle.BackColor = Color.FromArgb(217, 236, 250);
                }
            }

            dgvReservaciones.ClearSelection();
        }

        private void cboFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarReservaciones(negocio.FiltrarPorEstado(reservaciones, cboFiltro.Text));
        }

        private void dtpEntrada_ValueChanged(object sender, EventArgs e)
        {
            if (cargando)
            {
                return;
            }

            // La salida siempre debe ser posterior a la entrada
            if (dtpSalida.Value.Date <= dtpEntrada.Value.Date)
            {
                dtpSalida.Value = dtpEntrada.Value.Date.AddDays(1);
            }

            CambioDeDatos(sender, e);
        }

        // Si cambian fechas o huéspedes, hay que volver a buscar las habitaciones disponibles
        private void CambioDeDatos(object sender, EventArgs e)
        {
            if (cargando)
            {
                return;
            }

            cboHabitacion.Items.Clear();
            lblCosto.Text = "";
        }

        private void cboHabitacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            Habitacion habitacion = cboHabitacion.SelectedItem as Habitacion;

            if (habitacion == null)
            {
                lblCosto.Text = "";
                return;
            }

            int noches = (dtpSalida.Value.Date - dtpEntrada.Value.Date).Days;
            decimal costo = negocio.CalcularCostoEstimado(habitacion, dtpEntrada.Value, dtpSalida.Value);
            lblCosto.Text = "Noches: " + noches + "   Costo estimado: " + costo.ToString("N2");
        }

        private void btnBuscarHabitaciones_Click(object sender, EventArgs e)
        {
            try
            {
                List<Habitacion> disponibles = negocio.ListarHabitacionesDisponibles(dtpEntrada.Value, dtpSalida.Value, Convert.ToInt32(nudHuespedes.Value));

                cboHabitacion.Items.Clear();
                cboHabitacion.Items.AddRange(disponibles.ToArray());

                if (disponibles.Count == 0)
                {
                    lblCosto.Text = "";
                    MessageBox.Show("No hay habitaciones disponibles para esas fechas y esa cantidad de huéspedes", "Reservaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    cboHabitacion.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo buscar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvReservaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            idSeleccionado = Convert.ToInt32(dgvReservaciones.Rows[e.RowIndex].Cells[0].Value);
            Reservacion r = reservaciones.FirstOrDefault(x => x.IdReservacion == idSeleccionado);

            if (r == null)
            {
                return;
            }

            cargando = true;

            cboCliente.SelectedItem = clientes.FirstOrDefault(c => c.IdCliente == r.IdCliente);
            dtpEntrada.Value = r.FechaEntrada;
            dtpSalida.Value = r.FechaSalida;
            nudHuespedes.Value = r.CantidadHuespedes > 10 ? 10 : r.CantidadHuespedes;

            cboHabitacion.Items.Clear();
            Habitacion habitacion = new HabitacionDatos().BuscarPorId(r.IdHabitacion);

            if (habitacion != null)
            {
                cboHabitacion.Items.Add(habitacion);
                cboHabitacion.SelectedIndex = 0;
            }

            cargando = false;
            errorProvider.Clear();
        }

        private void LimpiarFormulario()
        {
            cargando = true;
            cboCliente.SelectedIndex = -1;
            dtpEntrada.Value = DateTime.Today;
            dtpSalida.Value = DateTime.Today.AddDays(1);
            nudHuespedes.Value = 1;
            cboHabitacion.Items.Clear();
            lblCosto.Text = "";
            cargando = false;

            idSeleccionado = 0;
            dgvReservaciones.ClearSelection();
            errorProvider.Clear();
        }

        private void btnReservar_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool valido = true;

            if (cboCliente.SelectedItem == null)
            {
                errorProvider.SetError(cboCliente, "Seleccione un cliente");
                valido = false;
            }

            if (cboHabitacion.SelectedItem == null)
            {
                errorProvider.SetError(cboHabitacion, "Busque y seleccione una habitación disponible");
                valido = false;
            }

            if (!valido)
            {
                return;
            }

            btnReservar.Enabled = false;

            try
            {
                Cliente cliente = (Cliente)cboCliente.SelectedItem;
                Habitacion habitacion = (Habitacion)cboHabitacion.SelectedItem;

                negocio.Crear(cliente.IdCliente, habitacion.IdHabitacion, dtpEntrada.Value, dtpSalida.Value, Convert.ToInt32(nudHuespedes.Value));

                MessageBox.Show("Reservación registrada correctamente", "Reservaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarReservaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo reservar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnReservar.Enabled = true;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una reservación de la tabla para modificarla", "Reservaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnModificar.Enabled = false;

            try
            {
                negocio.Modificar(idSeleccionado, dtpEntrada.Value, dtpSalida.Value, Convert.ToInt32(nudHuespedes.Value));

                MessageBox.Show("Reservación modificada correctamente", "Reservaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarReservaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnModificar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una reservación de la tabla para cancelarla", "Reservaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que desea cancelar esta reservación?", "Confirmar cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            btnCancelar.Enabled = false;

            try
            {
                negocio.Cancelar(idSeleccionado);

                MessageBox.Show("Reservación cancelada correctamente", "Reservaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarReservaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo cancelar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnCancelar.Enabled = true;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
    }
}
