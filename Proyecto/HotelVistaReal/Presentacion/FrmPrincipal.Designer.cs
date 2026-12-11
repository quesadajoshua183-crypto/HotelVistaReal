namespace HotelVistaReal.Presentacion
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlContenido = new Panel();
            pnlBienvenida = new Panel();
            lblBienvenida = new Label();
            lblUsuarioRol = new Label();
            lblAyuda = new Label();
            barraEstado = new StatusStrip();
            lblUsuarioActual = new ToolStripStatusLabel();
            lblFecha = new ToolStripStatusLabel();
            menuPrincipal = new MenuStrip();
            mnuInicio = new ToolStripMenuItem();
            mnuClientes = new ToolStripMenuItem();
            mnuHabitaciones = new ToolStripMenuItem();
            mnuReservaciones = new ToolStripMenuItem();
            mnuHospedaje = new ToolStripMenuItem();
            mnuFacturacion = new ToolStripMenuItem();
            mnuReportes = new ToolStripMenuItem();
            mnuDashboard = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            mnuCerrarSesion = new ToolStripMenuItem();
            pnlContenido.SuspendLayout();
            pnlBienvenida.SuspendLayout();
            barraEstado.SuspendLayout();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(244, 246, 249);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Size = new Size(1200, 662);
            pnlContenido.TabIndex = 0;
            pnlContenido.Name = "pnlContenido";
            // 
            // pnlBienvenida
            // 
            pnlBienvenida.Controls.Add(lblBienvenida);
            pnlBienvenida.Controls.Add(lblUsuarioRol);
            pnlBienvenida.Controls.Add(lblAyuda);
            pnlBienvenida.BackColor = Color.FromArgb(244, 246, 249);
            pnlBienvenida.Dock = DockStyle.Fill;
            pnlBienvenida.Size = new Size(1200, 662);
            pnlBienvenida.TabIndex = 1;
            pnlBienvenida.Name = "pnlBienvenida";
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblBienvenida.ForeColor = Color.FromArgb(31, 78, 121);
            lblBienvenida.Location = new Point(60, 70);
            lblBienvenida.Text = "Bienvenido(a)";
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Name = "lblBienvenida";
            // 
            // lblUsuarioRol
            // 
            lblUsuarioRol.AutoSize = true;
            lblUsuarioRol.Font = new Font("Segoe UI", 14F);
            lblUsuarioRol.ForeColor = Color.FromArgb(60, 60, 60);
            lblUsuarioRol.Location = new Point(64, 140);
            lblUsuarioRol.Text = "Usuario";
            lblUsuarioRol.TabIndex = 1;
            lblUsuarioRol.Name = "lblUsuarioRol";
            // 
            // lblAyuda
            // 
            lblAyuda.AutoSize = true;
            lblAyuda.Font = new Font("Segoe UI", 11F);
            lblAyuda.ForeColor = Color.FromArgb(108, 117, 125);
            lblAyuda.Location = new Point(64, 185);
            lblAyuda.Text = "Seleccione un módulo en el menú superior para comenzar.";
            lblAyuda.TabIndex = 2;
            lblAyuda.Name = "lblAyuda";
            // 
            // barraEstado
            // 
            barraEstado.Items.AddRange(new ToolStripItem[] { lblUsuarioActual, lblFecha });
            barraEstado.Size = new Size(1200, 22);
            barraEstado.TabIndex = 2;
            barraEstado.Name = "barraEstado";
            // 
            // lblUsuarioActual
            // 
            lblUsuarioActual.Spring = true;
            lblUsuarioActual.Text = "Usuario";
            lblUsuarioActual.TextAlign = ContentAlignment.MiddleLeft;
            lblUsuarioActual.Name = "lblUsuarioActual";
            // 
            // lblFecha
            // 
            lblFecha.Text = "Fecha";
            lblFecha.Name = "lblFecha";
            // 
            // menuPrincipal
            // 
            menuPrincipal.Items.AddRange(new ToolStripItem[] { mnuInicio, mnuClientes, mnuHabitaciones, mnuReservaciones, mnuHospedaje, mnuFacturacion, mnuReportes, mnuDashboard, mnuSalir, mnuCerrarSesion });
            menuPrincipal.BackColor = Color.FromArgb(31, 78, 121);
            menuPrincipal.Font = new Font("Segoe UI", 11F);
            menuPrincipal.ForeColor = Color.White;
            menuPrincipal.Padding = new Padding(8, 6, 8, 6);
            menuPrincipal.Size = new Size(1200, 36);
            menuPrincipal.TabIndex = 3;
            menuPrincipal.Name = "menuPrincipal";
            // 
            // mnuInicio
            // 
            mnuInicio.Text = "Inicio";
            mnuInicio.Name = "mnuInicio";
            mnuInicio.Click += mnuInicio_Click;
            // 
            // mnuClientes
            // 
            mnuClientes.Text = "Clientes";
            mnuClientes.Name = "mnuClientes";
            mnuClientes.Click += mnuClientes_Click;
            // 
            // mnuHabitaciones
            // 
            mnuHabitaciones.Text = "Habitaciones";
            mnuHabitaciones.Name = "mnuHabitaciones";
            mnuHabitaciones.Click += mnuHabitaciones_Click;
            // 
            // mnuReservaciones
            // 
            mnuReservaciones.Text = "Reservaciones";
            mnuReservaciones.Name = "mnuReservaciones";
            mnuReservaciones.Click += mnuReservaciones_Click;
            // 
            // mnuHospedaje
            // 
            mnuHospedaje.Text = "Hospedaje";
            mnuHospedaje.Name = "mnuHospedaje";
            mnuHospedaje.Click += mnuHospedaje_Click;
            // 
            // mnuFacturacion
            // 
            mnuFacturacion.Text = "Facturación";
            mnuFacturacion.Name = "mnuFacturacion";
            mnuFacturacion.Click += mnuFacturacion_Click;
            // 
            // mnuReportes
            // 
            mnuReportes.Text = "Reportes";
            mnuReportes.Name = "mnuReportes";
            mnuReportes.Click += mnuReportes_Click;
            // 
            // mnuDashboard
            // 
            mnuDashboard.Text = "Dashboard";
            mnuDashboard.Name = "mnuDashboard";
            mnuDashboard.Click += mnuDashboard_Click;
            // 
            // mnuSalir
            // 
            mnuSalir.Alignment = ToolStripItemAlignment.Right;
            mnuSalir.Text = "Salir";
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Click += mnuSalir_Click;
            // 
            // mnuCerrarSesion
            // 
            mnuCerrarSesion.Alignment = ToolStripItemAlignment.Right;
            mnuCerrarSesion.Text = "Cerrar sesión";
            mnuCerrarSesion.Name = "mnuCerrarSesion";
            mnuCerrarSesion.Click += mnuCerrarSesion_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            // 
            // FrmPrincipal
            // 
            Controls.Add(pnlBienvenida);
            Controls.Add(pnlContenido);
            Controls.Add(barraEstado);
            Controls.Add(menuPrincipal);
            ClientSize = new Size(1200, 720);
            MainMenuStrip = menuPrincipal;
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Vista Real - Sistema de Gestión Hotelera";
            WindowState = FormWindowState.Maximized;
            Load += FrmPrincipal_Load;
            Name = "FrmPrincipal";
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlBienvenida.ResumeLayout(false);
            pnlBienvenida.PerformLayout();
            barraEstado.ResumeLayout(false);
            barraEstado.PerformLayout();
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlContenido;
        private Panel pnlBienvenida;
        private Label lblBienvenida;
        private Label lblUsuarioRol;
        private Label lblAyuda;
        private StatusStrip barraEstado;
        private ToolStripStatusLabel lblUsuarioActual;
        private ToolStripStatusLabel lblFecha;
        private MenuStrip menuPrincipal;
        private ToolStripMenuItem mnuInicio;
        private ToolStripMenuItem mnuClientes;
        private ToolStripMenuItem mnuHabitaciones;
        private ToolStripMenuItem mnuReservaciones;
        private ToolStripMenuItem mnuHospedaje;
        private ToolStripMenuItem mnuFacturacion;
        private ToolStripMenuItem mnuReportes;
        private ToolStripMenuItem mnuDashboard;
        private ToolStripMenuItem mnuSalir;
        private ToolStripMenuItem mnuCerrarSesion;
    }
}
