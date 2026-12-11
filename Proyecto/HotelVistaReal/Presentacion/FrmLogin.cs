using HotelVistaReal.Datos;
using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmLogin : Form
    {

        private UsuarioNegocio negocio = new UsuarioNegocio(new UsuarioDatos());
        private int intentos = 0;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            lblHotel.Text = Configuracion.Obtener().NombreHotel;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            lblMensaje.Text = "";

            // Validación visual: campos obligatorios
            bool valido = true;

            if (txtUsuario.Text.Trim() == "")
            {
                errorProvider.SetError(txtUsuario, "Escriba el usuario");
                valido = false;
            }

            if (txtContrasena.Text == "")
            {
                errorProvider.SetError(txtContrasena, "Escriba la contraseña");
                valido = false;
            }

            if (!valido)
            {
                return;
            }

            btnIngresar.Enabled = false;

            try
            {
                negocio.IniciarSesion(txtUsuario.Text, txtContrasena.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                intentos++;
                lblMensaje.Text = Estilo.TextoError(ex);
                txtContrasena.Clear();
                txtContrasena.Focus();

                if (intentos >= 3)
                {
                    MessageBox.Show("Superó los 3 intentos permitidos. El sistema se cerrará.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    DialogResult = DialogResult.Cancel;
                }
            }
            finally
            {
                btnIngresar.Enabled = true;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void lblHotel_Click(object sender, EventArgs e)
        {

        }
    }
}
