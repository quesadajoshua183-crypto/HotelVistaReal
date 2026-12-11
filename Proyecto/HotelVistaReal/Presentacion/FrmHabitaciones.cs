using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;
using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmHabitaciones : Form
    {
        private HabitacionNegocio negocio = new HabitacionNegocio(new HabitacionDatos());
        private List<Habitacion> habitaciones = new List<Habitacion>();

        private int filaSeleccionada = -1;
        private int idSeleccionado = 0;

        public FrmHabitaciones()
        {
            InitializeComponent();
        }

        // Configura la tabla y los permisos; los controles ya vienen del diseñador
        private void ConfigurarPantalla()
        {
            Estilo.ConfigurarTabla(dgvHabitaciones);
            dgvHabitaciones.Columns.Add("Id", "ID");
            dgvHabitaciones.Columns.Add("Numero", "Número");
            dgvHabitaciones.Columns.Add("Tipo", "Tipo");
            dgvHabitaciones.Columns.Add("Capacidad", "Capacidad");
            dgvHabitaciones.Columns.Add("Tarifa", "Tarifa base");
            dgvHabitaciones.Columns.Add("TarifaNoche", "Tarifa por noche");
            dgvHabitaciones.Columns.Add("Estado", "Estado");
            dgvHabitaciones.Columns[0].Visible = false;

            // Solo el administrador puede agregar, modificar o eliminar habitaciones
            btnDisponible.Enabled = Sesion.PuedeEditar("EstadoHabitacion");

            if (!Sesion.PuedeEditar("Habitaciones"))
            {
                btnRegistrar.Enabled = false;
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
                lblSoloLectura.Text = "Su rol solo permite consultar las habitaciones.";
            }
        }

        private void FrmHabitaciones_Load(object sender, EventArgs e)
        {
            ConfigurarPantalla();
            CargarHabitaciones();
        }

        private void CargarHabitaciones()
        {
            try
            {
                habitaciones = negocio.ListarHabitaciones();
                MostrarHabitaciones(negocio.FiltrarPorEstado(habitaciones, cboFiltro.Text));
                MostrarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las habitaciones:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarHabitaciones(List<Habitacion> lista)
        {
            dgvHabitaciones.Rows.Clear();

            foreach (Habitacion habitacion in lista)
            {
                // CalcularTarifaNoche es polimórfico: la Suite cobra distinto que las demás
                int fila = dgvHabitaciones.Rows.Add(habitacion.IdHabitacion, habitacion.NumeroHabitacion, habitacion.Tipo, habitacion.Capacidad,
                                                    habitacion.Tarifa.ToString("N2"), habitacion.CalcularTarifaNoche().ToString("N2"), habitacion.Estado);

                dgvHabitaciones.Rows[fila].DefaultCellStyle.BackColor = ColorDelEstado(habitacion.Estado);
            }

            dgvHabitaciones.ClearSelection();
        }

        private Color ColorDelEstado(string estado)
        {
            if (estado == "Disponible")
            {
                return Color.FromArgb(222, 241, 227);
            }

            if (estado == "Ocupada")
            {
                return Color.FromArgb(250, 220, 220);
            }

            if (estado == "Reservada")
            {
                return Color.FromArgb(255, 243, 205);
            }

            if (estado == "Limpieza")
            {
                return Color.FromArgb(217, 236, 250);
            }

            return Color.FromArgb(232, 232, 232);
        }

        // Usa el Dictionary que cuenta las habitaciones por estado
        private void MostrarResumen()
        {
            Dictionary<string, int> conteo = negocio.ContarPorEstado();
            string texto = "Total: " + habitaciones.Count + "     ";

            foreach (KeyValuePair<string, int> par in conteo)
            {
                texto += par.Key + ": " + par.Value + "     ";
            }

            lblResumen.Text = texto;
        }

        private void cboFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarHabitaciones(negocio.FiltrarPorEstado(habitaciones, cboFiltro.Text));
        }

        private void dgvHabitaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                filaSeleccionada = e.RowIndex;
                idSeleccionado = Convert.ToInt32(dgvHabitaciones.Rows[e.RowIndex].Cells[0].Value);

                Habitacion habitacion = habitaciones.FirstOrDefault(h => h.IdHabitacion == idSeleccionado);

                if (habitacion != null)
                {
                    txtNumero.Text = habitacion.NumeroHabitacion.ToString();
                    cboTipo.Text = habitacion.Tipo;
                    nudCapacidad.Value = habitacion.Capacidad > 10 ? 10 : habitacion.Capacidad;
                    txtTarifa.Text = habitacion.Tarifa.ToString("0.##");
                    cboEstado.Text = habitacion.Estado;
                    errorProvider.Clear();
                }
            }
        }

        // Validación visual: revisa los campos y avisa con un icono rojo
        private bool ValidarFormulario(out int numero, out decimal tarifa)
        {
            errorProvider.Clear();
            bool valido = true;

            if (!int.TryParse(txtNumero.Text.Trim(), out numero) || numero <= 0)
            {
                errorProvider.SetError(txtNumero, "Escriba un número de habitación mayor que cero");
                valido = false;
            }

            if (!decimal.TryParse(txtTarifa.Text.Trim(), out tarifa) || tarifa <= 0)
            {
                errorProvider.SetError(txtTarifa, "Escriba una tarifa mayor que cero");
                valido = false;
            }

            return valido;
        }

        private void LimpiarFormulario()
        {
            txtNumero.Clear();
            txtTarifa.Clear();
            cboTipo.SelectedIndex = 0;
            cboEstado.SelectedIndex = 0;
            nudCapacidad.Value = 2;
            idSeleccionado = 0;
            filaSeleccionada = -1;
            dgvHabitaciones.ClearSelection();
            errorProvider.Clear();
            txtNumero.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            int numero;
            decimal tarifa;

            if (!ValidarFormulario(out numero, out tarifa))
            {
                return;
            }

            btnRegistrar.Enabled = false;

            try
            {
                negocio.RegistrarHabitacion(numero, cboTipo.Text, Convert.ToInt32(nudCapacidad.Value), tarifa);

                MessageBox.Show("Habitación registrada correctamente", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarHabitaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo registrar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnRegistrar.Enabled = true;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una habitación de la tabla para modificarla", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int numero;
            decimal tarifa;

            if (!ValidarFormulario(out numero, out tarifa))
            {
                return;
            }

            btnModificar.Enabled = false;

            try
            {
                negocio.ModificarHabitacion(idSeleccionado, numero, cboTipo.Text, Convert.ToInt32(nudCapacidad.Value), tarifa, cboEstado.Text);

                MessageBox.Show("Habitación modificada correctamente", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarHabitaciones();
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

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0 || filaSeleccionada < 0)
            {
                MessageBox.Show("Seleccione una habitación de la tabla para eliminarla", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int numero = Convert.ToInt32(dgvHabitaciones.Rows[filaSeleccionada].Cells[1].Value);

            DialogResult respuesta = MessageBox.Show("¿Seguro que desea eliminar la habitación " + numero + "?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            btnEliminar.Enabled = false;

            try
            {
                negocio.EliminarHabitacion(numero);

                MessageBox.Show("Habitación eliminada correctamente", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarHabitaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnEliminar.Enabled = true;
            }
        }

        private void btnDisponible_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0 || filaSeleccionada < 0)
            {
                MessageBox.Show("Seleccione una habitación de la tabla", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnDisponible.Enabled = false;

            try
            {
                int numero = Convert.ToInt32(dgvHabitaciones.Rows[filaSeleccionada].Cells[1].Value);
                negocio.MarcarDisponible(numero);

                MessageBox.Show("La habitación " + numero + " quedó Disponible", "Habitaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarHabitaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Estilo.TextoError(ex), "No se pudo cambiar el estado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnDisponible.Enabled = true;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
    }
}
