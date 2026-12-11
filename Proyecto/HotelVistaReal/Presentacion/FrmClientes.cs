using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;
using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmClientes : Form
    {
        private ClienteNegocio negocio = new ClienteNegocio(new ClienteDatos());
        private List<Cliente> clientes = new List<Cliente>();

        private int filaSeleccionada = -1;
        private int idSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
        }

        // Configura la tabla y los permisos; los controles ya vienen del diseñador
        private void ConfigurarPantalla()
        {
            Estilo.ConfigurarTabla(dgvClientes);
            dgvClientes.Columns.Add("Id", "ID");
            dgvClientes.Columns.Add("Identificacion", "Identificación");
            dgvClientes.Columns.Add("Nombre", "Nombre");
            dgvClientes.Columns.Add("Apellidos", "Apellidos");
            dgvClientes.Columns.Add("Telefono", "Teléfono");
            dgvClientes.Columns.Add("Correo", "Correo");
            dgvClientes.Columns.Add("Direccion", "Dirección");
            dgvClientes.Columns[0].Visible = false;

            // Permisos según el rol: sin permiso solo puede consultar
            if (!Sesion.PuedeEditar("Clientes"))
            {
                btnRegistrar.Enabled = false;
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
                lblSoloLectura.Text = "Su rol solo permite consultar los clientes.";
            }
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            ConfigurarPantalla();
            CargarClientes();
        }

        private void CargarClientes()
        {
            try
            {
                clientes = negocio.Listar();
                MostrarClientes(negocio.Filtrar(clientes, txtBuscar.Text));
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los clientes:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarClientes(List<Cliente> lista)
        {
            dgvClientes.Rows.Clear();

            foreach (Cliente cliente in lista)
            {
                dgvClientes.Rows.Add(cliente.IdCliente, cliente.Identificacion, cliente.Nombre, cliente.Apellidos, cliente.Telefono, cliente.Correo, cliente.Direccion);
            }

            lblTotal.Text = "Total: " + lista.Count + " clientes";
            dgvClientes.ClearSelection();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            MostrarClientes(negocio.Filtrar(clientes, txtBuscar.Text));
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                filaSeleccionada = e.RowIndex;
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

                idSeleccionado = Convert.ToInt32(fila.Cells[0].Value);
                txtIdentificacion.Text = fila.Cells[1].Value.ToString();
                txtNombre.Text = fila.Cells[2].Value.ToString();
                txtApellidos.Text = fila.Cells[3].Value.ToString();
                txtTelefono.Text = fila.Cells[4].Value.ToString();
                txtCorreo.Text = fila.Cells[5].Value.ToString();
                txtDireccion.Text = fila.Cells[6].Value.ToString();
                errorProvider.Clear();
            }
        }

        private Cliente LeerFormulario()
        {
            Cliente cliente = new Cliente();
            cliente.IdCliente = idSeleccionado;
            cliente.Identificacion = txtIdentificacion.Text.Trim();
            cliente.Nombre = txtNombre.Text.Trim();
            cliente.Apellidos = txtApellidos.Text.Trim();
            cliente.Telefono = txtTelefono.Text.Trim();
            cliente.Correo = txtCorreo.Text.Trim();
            cliente.Direccion = txtDireccion.Text.Trim();
            return cliente;
        }

        // Validación visual: marca con un icono rojo los campos con problemas
        private bool ValidarFormulario()
        {
            errorProvider.Clear();
            bool valido = true;

            if (txtIdentificacion.Text.Trim() == "")
            {
                errorProvider.SetError(txtIdentificacion, "La identificación es obligatoria");
                valido = false;
            }

            if (txtNombre.Text.Trim() == "")
            {
                errorProvider.SetError(txtNombre, "El nombre es obligatorio");
                valido = false;
            }

            if (txtApellidos.Text.Trim() == "")
            {
                errorProvider.SetError(txtApellidos, "Los apellidos son obligatorios");
                valido = false;
            }

            if (txtCorreo.Text.Trim() != "" && !txtCorreo.Text.Contains("@"))
            {
                errorProvider.SetError(txtCorreo, "El correo debe llevar @");
                valido = false;
            }

            return valido;
        }

        private void LimpiarFormulario()
        {
            txtIdentificacion.Clear();
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            idSeleccionado = 0;
            filaSeleccionada = -1;
            dgvClientes.ClearSelection();
            errorProvider.Clear();
            txtIdentificacion.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
            {
                return;
            }

            btnRegistrar.Enabled = false;

            try
            {
                Cliente cliente = LeerFormulario();
                cliente.IdCliente = 0;
                negocio.Registrar(cliente);

                MessageBox.Show("Cliente registrado correctamente", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarClientes();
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
                MessageBox.Show("Seleccione un cliente de la tabla para modificarlo", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidarFormulario())
            {
                return;
            }

            btnModificar.Enabled = false;

            try
            {
                negocio.Modificar(LeerFormulario());

                MessageBox.Show("Cliente modificado correctamente", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarClientes();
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
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente de la tabla para eliminarlo", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que desea eliminar a " + txtNombre.Text + " " + txtApellidos.Text + "?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            btnEliminar.Enabled = false;

            try
            {
                negocio.Eliminar(idSeleccionado);

                MessageBox.Show("Cliente eliminado correctamente", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarClientes();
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

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
    }
}
