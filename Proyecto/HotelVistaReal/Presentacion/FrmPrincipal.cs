using HotelVistaReal.Datos;
using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmPrincipal : Form
    {
        public bool CerrarSesionSolicitado { get; private set; }

        private Form hijoActual;

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            string hotel = Configuracion.Obtener().NombreHotel;

            Text = hotel + " - Sistema de Gestión Hotelera";
            lblBienvenida.Text = "Bienvenido(a) a " + hotel;
            lblUsuarioRol.Text = Sesion.UsuarioActual.Nombre + "  (" + Sesion.UsuarioActual.NombreRol + ")";
            lblUsuarioActual.Text = "Usuario: " + Sesion.UsuarioActual.Nombre + "   |   Rol: " + Sesion.UsuarioActual.NombreRol;
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

            // Solo se muestran los módulos que el rol puede ver
            mnuClientes.Visible = Sesion.PuedeVer("Clientes");
            mnuHabitaciones.Visible = Sesion.PuedeVer("Habitaciones");
            mnuReservaciones.Visible = Sesion.PuedeVer("Reservaciones");
            mnuHospedaje.Visible = Sesion.PuedeVer("Hospedaje");
            mnuFacturacion.Visible = Sesion.PuedeVer("Facturacion");
            mnuReportes.Visible = Sesion.PuedeVer("Reportes");
            mnuDashboard.Visible = Sesion.PuedeVer("Dashboard");
        }

        private void LimpiarContenido()
        {
            if (hijoActual != null)
            {
                hijoActual.Close();
                hijoActual.Dispose();
                hijoActual = null;
            }

            pnlContenido.Controls.Clear();
        }

        // Muestra un formulario dentro del panel central
        private void AbrirFormulario(Form hijo)
        {
            LimpiarContenido();
            pnlBienvenida.Visible = false;

            hijo.TopLevel = false;
            hijo.FormBorderStyle = FormBorderStyle.None;
            hijo.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(hijo);
            hijoActual = hijo;
            hijo.Show();
        }

        private void mnuInicio_Click(object sender, EventArgs e)
        {
            LimpiarContenido();
            pnlBienvenida.Visible = true;
        }

        private void mnuClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmClientes());
        }

        private void mnuHabitaciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmHabitaciones());
        }

        private void mnuReservaciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReservaciones());
        }

        private void mnuHospedaje_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmHospedaje());
        }

        private void mnuFacturacion_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmFacturacion());
        }

        private void mnuReportes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReportes());
        }

        private void mnuDashboard_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmDashboard());
        }

        private void mnuCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea cerrar la sesión?", "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                CerrarSesionSolicitado = true;
                Close();
            }
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
