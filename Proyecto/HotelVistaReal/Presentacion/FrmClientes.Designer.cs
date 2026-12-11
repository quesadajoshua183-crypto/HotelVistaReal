namespace HotelVistaReal.Presentacion
{
    partial class FrmClientes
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
            components = new System.ComponentModel.Container();
            pnlTabla = new Panel();
            dgvClientes = new DataGridView();
            pnlBusqueda = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            lblTotal = new Label();
            pnlFormulario = new Panel();
            lblTitulo = new Label();
            lblIdentificacion = new Label();
            txtIdentificacion = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellidos = new Label();
            txtApellidos = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            btnRegistrar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            lblSoloLectura = new Label();
            errorProvider = new ErrorProvider(components);
            pnlTabla.SuspendLayout();
            pnlBusqueda.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlTabla
            // 
            pnlTabla.Controls.Add(dgvClientes);
            pnlTabla.Controls.Add(pnlBusqueda);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Padding = new Padding(15);
            pnlTabla.Size = new Size(760, 680);
            pnlTabla.TabIndex = 0;
            pnlTabla.Name = "pnlTabla";
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Dock = DockStyle.Fill;
            dgvClientes.MultiSelect = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.TabIndex = 0;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // pnlBusqueda
            // 
            pnlBusqueda.Controls.Add(lblBuscar);
            pnlBusqueda.Controls.Add(txtBuscar);
            pnlBusqueda.Controls.Add(lblTotal);
            pnlBusqueda.Dock = DockStyle.Top;
            pnlBusqueda.Size = new Size(760, 50);
            pnlBusqueda.TabIndex = 1;
            pnlBusqueda.Name = "pnlBusqueda";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9.5F);
            lblBuscar.ForeColor = Color.FromArgb(60, 60, 60);
            lblBuscar.Location = new Point(0, 14);
            lblBuscar.Text = "Buscar cliente:";
            lblBuscar.TabIndex = 0;
            lblBuscar.Name = "lblBuscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10.5F);
            txtBuscar.Location = new Point(150, 8);
            txtBuscar.Size = new Size(300, 27);
            txtBuscar.TabIndex = 1;
            txtBuscar.Name = "txtBuscar";
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9.5F);
            lblTotal.ForeColor = Color.FromArgb(60, 60, 60);
            lblTotal.Location = new Point(470, 14);
            lblTotal.Text = "Total: 0 clientes";
            lblTotal.TabIndex = 2;
            lblTotal.Name = "lblTotal";
            // 
            // pnlFormulario
            // 
            pnlFormulario.Controls.Add(lblTitulo);
            pnlFormulario.Controls.Add(lblIdentificacion);
            pnlFormulario.Controls.Add(txtIdentificacion);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblApellidos);
            pnlFormulario.Controls.Add(txtApellidos);
            pnlFormulario.Controls.Add(lblTelefono);
            pnlFormulario.Controls.Add(txtTelefono);
            pnlFormulario.Controls.Add(lblCorreo);
            pnlFormulario.Controls.Add(txtCorreo);
            pnlFormulario.Controls.Add(lblDireccion);
            pnlFormulario.Controls.Add(txtDireccion);
            pnlFormulario.Controls.Add(btnRegistrar);
            pnlFormulario.Controls.Add(btnModificar);
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Controls.Add(lblSoloLectura);
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Dock = DockStyle.Left;
            pnlFormulario.Size = new Size(340, 680);
            pnlFormulario.TabIndex = 1;
            pnlFormulario.Name = "pnlFormulario";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Text = "Datos del cliente";
            lblTitulo.TabIndex = 0;
            lblTitulo.Name = "lblTitulo";
            // 
            // lblIdentificacion
            // 
            lblIdentificacion.AutoSize = true;
            lblIdentificacion.Font = new Font("Segoe UI", 9.5F);
            lblIdentificacion.ForeColor = Color.FromArgb(60, 60, 60);
            lblIdentificacion.Location = new Point(20, 60);
            lblIdentificacion.Text = "Identificación *";
            lblIdentificacion.TabIndex = 1;
            lblIdentificacion.Name = "lblIdentificacion";
            // 
            // txtIdentificacion
            // 
            txtIdentificacion.Font = new Font("Segoe UI", 10.5F);
            txtIdentificacion.Location = new Point(20, 84);
            txtIdentificacion.Size = new Size(290, 27);
            txtIdentificacion.TabIndex = 2;
            txtIdentificacion.Name = "txtIdentificacion";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9.5F);
            lblNombre.ForeColor = Color.FromArgb(60, 60, 60);
            lblNombre.Location = new Point(20, 124);
            lblNombre.Text = "Nombre *";
            lblNombre.TabIndex = 3;
            lblNombre.Name = "lblNombre";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 10.5F);
            txtNombre.Location = new Point(20, 148);
            txtNombre.Size = new Size(290, 27);
            txtNombre.TabIndex = 4;
            txtNombre.Name = "txtNombre";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Font = new Font("Segoe UI", 9.5F);
            lblApellidos.ForeColor = Color.FromArgb(60, 60, 60);
            lblApellidos.Location = new Point(20, 188);
            lblApellidos.Text = "Apellidos *";
            lblApellidos.TabIndex = 5;
            lblApellidos.Name = "lblApellidos";
            // 
            // txtApellidos
            // 
            txtApellidos.Font = new Font("Segoe UI", 10.5F);
            txtApellidos.Location = new Point(20, 212);
            txtApellidos.Size = new Size(290, 27);
            txtApellidos.TabIndex = 6;
            txtApellidos.Name = "txtApellidos";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9.5F);
            lblTelefono.ForeColor = Color.FromArgb(60, 60, 60);
            lblTelefono.Location = new Point(20, 252);
            lblTelefono.Text = "Teléfono (8 números)";
            lblTelefono.TabIndex = 7;
            lblTelefono.Name = "lblTelefono";
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 10.5F);
            txtTelefono.Location = new Point(20, 276);
            txtTelefono.Size = new Size(290, 27);
            txtTelefono.TabIndex = 8;
            txtTelefono.Name = "txtTelefono";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 9.5F);
            lblCorreo.ForeColor = Color.FromArgb(60, 60, 60);
            lblCorreo.Location = new Point(20, 316);
            lblCorreo.Text = "Correo";
            lblCorreo.TabIndex = 9;
            lblCorreo.Name = "lblCorreo";
            // 
            // txtCorreo
            // 
            txtCorreo.Font = new Font("Segoe UI", 10.5F);
            txtCorreo.Location = new Point(20, 340);
            txtCorreo.Size = new Size(290, 27);
            txtCorreo.TabIndex = 10;
            txtCorreo.Name = "txtCorreo";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 9.5F);
            lblDireccion.ForeColor = Color.FromArgb(60, 60, 60);
            lblDireccion.Location = new Point(20, 380);
            lblDireccion.Text = "Dirección";
            lblDireccion.TabIndex = 11;
            lblDireccion.Name = "lblDireccion";
            // 
            // txtDireccion
            // 
            txtDireccion.Font = new Font("Segoe UI", 10.5F);
            txtDireccion.Location = new Point(20, 404);
            txtDireccion.Size = new Size(290, 27);
            txtDireccion.TabIndex = 12;
            txtDireccion.Name = "txtDireccion";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(39, 130, 70);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(20, 460);
            btnRegistrar.Size = new Size(140, 38);
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.TabIndex = 13;
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(31, 78, 121);
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.FlatAppearance.BorderSize = 0;
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(170, 460);
            btnModificar.Size = new Size(140, 38);
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.TabIndex = 14;
            btnModificar.Name = "btnModificar";
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(192, 57, 43);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(20, 506);
            btnEliminar.Size = new Size(140, 38);
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.TabIndex = 15;
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(170, 506);
            btnLimpiar.Size = new Size(140, 38);
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblSoloLectura
            // 
            lblSoloLectura.AutoSize = false;
            lblSoloLectura.Font = new Font("Segoe UI", 9.5F);
            lblSoloLectura.ForeColor = Color.FromArgb(230, 126, 34);
            lblSoloLectura.Location = new Point(20, 556);
            lblSoloLectura.Size = new Size(290, 40);
            lblSoloLectura.Text = "";
            lblSoloLectura.TabIndex = 17;
            lblSoloLectura.Name = "lblSoloLectura";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            // 
            // FrmClientes
            // 
            Controls.Add(pnlTabla);
            Controls.Add(pnlFormulario);
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Text = "Clientes";
            Load += FrmClientes_Load;
            Name = "FrmClientes";
            pnlTabla.ResumeLayout(false);
            pnlTabla.PerformLayout();
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTabla;
        private DataGridView dgvClientes;
        private Panel pnlBusqueda;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Label lblTotal;
        private Panel pnlFormulario;
        private Label lblTitulo;
        private Label lblIdentificacion;
        private TextBox txtIdentificacion;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblApellidos;
        private TextBox txtApellidos;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Button btnRegistrar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Label lblSoloLectura;
        private ErrorProvider errorProvider;
    }
}
