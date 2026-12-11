namespace HotelVistaReal.Presentacion
{
    partial class FrmHospedaje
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
            dgvHospedajes = new DataGridView();
            pnlServicios = new Panel();
            dgvServicios = new DataGridView();
            lblTotalServicios = new Label();
            lblTituloServicios = new Label();
            pnlSuperior = new Panel();
            lblMostrar = new Label();
            cboFiltro = new ComboBox();
            pnlAcciones = new Panel();
            lblPaso1 = new Label();
            lblReservacion = new Label();
            cboReservacion = new ComboBox();
            btnCheckIn = new Button();
            lblPaso2 = new Label();
            lblServicio = new Label();
            cboServicio = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            btnAgregarServicio = new Button();
            btnQuitarServicio = new Button();
            lblPaso3 = new Label();
            lblInfoCheckOut = new Label();
            btnCheckOut = new Button();
            btnAnular = new Button();
            lblSoloLectura = new Label();
            errorProvider = new ErrorProvider(components);
            pnlTabla.SuspendLayout();
            pnlServicios.SuspendLayout();
            pnlSuperior.SuspendLayout();
            pnlAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHospedajes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlTabla
            // 
            pnlTabla.Controls.Add(dgvHospedajes);
            pnlTabla.Controls.Add(pnlServicios);
            pnlTabla.Controls.Add(pnlSuperior);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Padding = new Padding(15);
            pnlTabla.Size = new Size(760, 680);
            pnlTabla.TabIndex = 0;
            pnlTabla.Name = "pnlTabla";
            // 
            // dgvHospedajes
            // 
            dgvHospedajes.AllowUserToAddRows = false;
            dgvHospedajes.AllowUserToDeleteRows = false;
            dgvHospedajes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHospedajes.BackgroundColor = Color.White;
            dgvHospedajes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHospedajes.Dock = DockStyle.Fill;
            dgvHospedajes.MultiSelect = false;
            dgvHospedajes.ReadOnly = true;
            dgvHospedajes.RowHeadersVisible = false;
            dgvHospedajes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHospedajes.TabIndex = 0;
            dgvHospedajes.Name = "dgvHospedajes";
            dgvHospedajes.CellClick += dgvHospedajes_CellClick;
            // 
            // pnlServicios
            // 
            pnlServicios.Controls.Add(dgvServicios);
            pnlServicios.Controls.Add(lblTotalServicios);
            pnlServicios.Controls.Add(lblTituloServicios);
            pnlServicios.Dock = DockStyle.Bottom;
            pnlServicios.Padding = new Padding(0, 10, 0, 0);
            pnlServicios.Size = new Size(760, 250);
            pnlServicios.TabIndex = 1;
            pnlServicios.Name = "pnlServicios";
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToDeleteRows = false;
            dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicios.BackgroundColor = Color.White;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.Dock = DockStyle.Fill;
            dgvServicios.MultiSelect = false;
            dgvServicios.ReadOnly = true;
            dgvServicios.RowHeadersVisible = false;
            dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicios.TabIndex = 0;
            dgvServicios.Name = "dgvServicios";
            // 
            // lblTotalServicios
            // 
            lblTotalServicios.AutoSize = false;
            lblTotalServicios.Dock = DockStyle.Bottom;
            lblTotalServicios.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalServicios.ForeColor = Color.FromArgb(60, 60, 60);
            lblTotalServicios.Size = new Size(760, 30);
            lblTotalServicios.TextAlign = ContentAlignment.MiddleRight;
            lblTotalServicios.Text = "Total en servicios: 0.00";
            lblTotalServicios.TabIndex = 1;
            lblTotalServicios.Name = "lblTotalServicios";
            // 
            // lblTituloServicios
            // 
            lblTituloServicios.AutoSize = false;
            lblTituloServicios.Dock = DockStyle.Top;
            lblTituloServicios.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloServicios.ForeColor = Color.FromArgb(31, 78, 121);
            lblTituloServicios.Size = new Size(760, 30);
            lblTituloServicios.Text = "Servicios del hospedaje seleccionado";
            lblTituloServicios.TabIndex = 2;
            lblTituloServicios.Name = "lblTituloServicios";
            // 
            // pnlSuperior
            // 
            pnlSuperior.Controls.Add(lblMostrar);
            pnlSuperior.Controls.Add(cboFiltro);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Size = new Size(760, 50);
            pnlSuperior.TabIndex = 2;
            pnlSuperior.Name = "pnlSuperior";
            // 
            // lblMostrar
            // 
            lblMostrar.AutoSize = true;
            lblMostrar.Font = new Font("Segoe UI", 9.5F);
            lblMostrar.ForeColor = Color.FromArgb(60, 60, 60);
            lblMostrar.Location = new Point(0, 14);
            lblMostrar.Text = "Mostrar:";
            lblMostrar.TabIndex = 0;
            lblMostrar.Name = "lblMostrar";
            // 
            // cboFiltro
            // 
            cboFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltro.Font = new Font("Segoe UI", 10.5F);
            cboFiltro.FormattingEnabled = true;
            cboFiltro.Items.AddRange(new object[] { "Activos", "Todos" });
            cboFiltro.Location = new Point(80, 8);
            cboFiltro.Size = new Size(200, 28);
            cboFiltro.SelectedIndex = 0;
            cboFiltro.TabIndex = 1;
            cboFiltro.Name = "cboFiltro";
            cboFiltro.SelectedIndexChanged += cboFiltro_SelectedIndexChanged;
            // 
            // pnlAcciones
            // 
            pnlAcciones.Controls.Add(lblPaso1);
            pnlAcciones.Controls.Add(lblReservacion);
            pnlAcciones.Controls.Add(cboReservacion);
            pnlAcciones.Controls.Add(btnCheckIn);
            pnlAcciones.Controls.Add(lblPaso2);
            pnlAcciones.Controls.Add(lblServicio);
            pnlAcciones.Controls.Add(cboServicio);
            pnlAcciones.Controls.Add(lblCantidad);
            pnlAcciones.Controls.Add(nudCantidad);
            pnlAcciones.Controls.Add(btnAgregarServicio);
            pnlAcciones.Controls.Add(btnQuitarServicio);
            pnlAcciones.Controls.Add(lblPaso3);
            pnlAcciones.Controls.Add(lblInfoCheckOut);
            pnlAcciones.Controls.Add(btnCheckOut);
            pnlAcciones.Controls.Add(btnAnular);
            pnlAcciones.Controls.Add(lblSoloLectura);
            pnlAcciones.BackColor = Color.White;
            pnlAcciones.Dock = DockStyle.Left;
            pnlAcciones.Size = new Size(360, 680);
            pnlAcciones.TabIndex = 1;
            pnlAcciones.Name = "pnlAcciones";
            // 
            // lblPaso1
            // 
            lblPaso1.AutoSize = true;
            lblPaso1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPaso1.ForeColor = Color.FromArgb(31, 78, 121);
            lblPaso1.Location = new Point(20, 15);
            lblPaso1.Text = "1. Check-in";
            lblPaso1.TabIndex = 0;
            lblPaso1.Name = "lblPaso1";
            // 
            // lblReservacion
            // 
            lblReservacion.AutoSize = true;
            lblReservacion.Font = new Font("Segoe UI", 9.5F);
            lblReservacion.ForeColor = Color.FromArgb(60, 60, 60);
            lblReservacion.Location = new Point(20, 50);
            lblReservacion.Text = "Reservación pendiente";
            lblReservacion.TabIndex = 1;
            lblReservacion.Name = "lblReservacion";
            // 
            // cboReservacion
            // 
            cboReservacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReservacion.Font = new Font("Segoe UI", 10.5F);
            cboReservacion.FormattingEnabled = true;
            cboReservacion.Location = new Point(20, 74);
            cboReservacion.Size = new Size(320, 28);
            cboReservacion.TabIndex = 2;
            cboReservacion.Name = "cboReservacion";
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.FromArgb(39, 130, 70);
            btnCheckIn.Cursor = Cursors.Hand;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(20, 112);
            btnCheckIn.Size = new Size(320, 38);
            btnCheckIn.Text = "Registrar check-in";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.TabIndex = 3;
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // lblPaso2
            // 
            lblPaso2.AutoSize = true;
            lblPaso2.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPaso2.ForeColor = Color.FromArgb(31, 78, 121);
            lblPaso2.Location = new Point(20, 175);
            lblPaso2.Text = "2. Servicios";
            lblPaso2.TabIndex = 4;
            lblPaso2.Name = "lblPaso2";
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Font = new Font("Segoe UI", 9.5F);
            lblServicio.ForeColor = Color.FromArgb(60, 60, 60);
            lblServicio.Location = new Point(20, 210);
            lblServicio.Text = "Servicio";
            lblServicio.TabIndex = 5;
            lblServicio.Name = "lblServicio";
            // 
            // cboServicio
            // 
            cboServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboServicio.Font = new Font("Segoe UI", 10.5F);
            cboServicio.FormattingEnabled = true;
            cboServicio.Location = new Point(20, 234);
            cboServicio.Size = new Size(320, 28);
            cboServicio.TabIndex = 6;
            cboServicio.Name = "cboServicio";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9.5F);
            lblCantidad.ForeColor = Color.FromArgb(60, 60, 60);
            lblCantidad.Location = new Point(20, 274);
            lblCantidad.Text = "Cantidad";
            lblCantidad.TabIndex = 7;
            lblCantidad.Name = "lblCantidad";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 10.5F);
            nudCantidad.Location = new Point(20, 298);
            nudCantidad.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Size = new Size(120, 27);
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.TabIndex = 8;
            nudCantidad.Name = "nudCantidad";
            // 
            // btnAgregarServicio
            // 
            btnAgregarServicio.BackColor = Color.FromArgb(31, 78, 121);
            btnAgregarServicio.Cursor = Cursors.Hand;
            btnAgregarServicio.FlatAppearance.BorderSize = 0;
            btnAgregarServicio.FlatStyle = FlatStyle.Flat;
            btnAgregarServicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregarServicio.ForeColor = Color.White;
            btnAgregarServicio.Location = new Point(20, 336);
            btnAgregarServicio.Size = new Size(320, 38);
            btnAgregarServicio.Text = "Agregar al hospedaje seleccionado";
            btnAgregarServicio.UseVisualStyleBackColor = false;
            btnAgregarServicio.TabIndex = 9;
            btnAgregarServicio.Name = "btnAgregarServicio";
            btnAgregarServicio.Click += btnAgregarServicio_Click;
            // 
            // btnQuitarServicio
            // 
            btnQuitarServicio.BackColor = Color.FromArgb(108, 117, 125);
            btnQuitarServicio.Cursor = Cursors.Hand;
            btnQuitarServicio.FlatAppearance.BorderSize = 0;
            btnQuitarServicio.FlatStyle = FlatStyle.Flat;
            btnQuitarServicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuitarServicio.ForeColor = Color.White;
            btnQuitarServicio.Location = new Point(20, 382);
            btnQuitarServicio.Size = new Size(320, 38);
            btnQuitarServicio.Text = "Quitar servicio seleccionado";
            btnQuitarServicio.UseVisualStyleBackColor = false;
            btnQuitarServicio.TabIndex = 10;
            btnQuitarServicio.Name = "btnQuitarServicio";
            btnQuitarServicio.Click += btnQuitarServicio_Click;
            // 
            // lblPaso3
            // 
            lblPaso3.AutoSize = true;
            lblPaso3.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPaso3.ForeColor = Color.FromArgb(31, 78, 121);
            lblPaso3.Location = new Point(20, 440);
            lblPaso3.Text = "3. Check-out";
            lblPaso3.TabIndex = 11;
            lblPaso3.Name = "lblPaso3";
            // 
            // lblInfoCheckOut
            // 
            lblInfoCheckOut.AutoSize = false;
            lblInfoCheckOut.Font = new Font("Segoe UI", 9.5F);
            lblInfoCheckOut.ForeColor = Color.FromArgb(108, 117, 125);
            lblInfoCheckOut.Location = new Point(20, 474);
            lblInfoCheckOut.Size = new Size(320, 44);
            lblInfoCheckOut.Text = "Seleccione un hospedaje activo en la tabla.";
            lblInfoCheckOut.TabIndex = 12;
            lblInfoCheckOut.Name = "lblInfoCheckOut";
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.FromArgb(230, 126, 34);
            btnCheckOut.Cursor = Cursors.Hand;
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckOut.ForeColor = Color.White;
            btnCheckOut.Location = new Point(20, 522);
            btnCheckOut.Size = new Size(320, 38);
            btnCheckOut.Text = "Registrar check-out";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.TabIndex = 13;
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // btnAnular
            // 
            btnAnular.BackColor = Color.FromArgb(192, 57, 43);
            btnAnular.Cursor = Cursors.Hand;
            btnAnular.FlatAppearance.BorderSize = 0;
            btnAnular.FlatStyle = FlatStyle.Flat;
            btnAnular.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAnular.ForeColor = Color.White;
            btnAnular.Location = new Point(20, 568);
            btnAnular.Size = new Size(320, 38);
            btnAnular.Text = "Anular check-in";
            btnAnular.UseVisualStyleBackColor = false;
            btnAnular.TabIndex = 14;
            btnAnular.Name = "btnAnular";
            btnAnular.Click += btnAnular_Click;
            // 
            // lblSoloLectura
            // 
            lblSoloLectura.AutoSize = false;
            lblSoloLectura.Font = new Font("Segoe UI", 9.5F);
            lblSoloLectura.ForeColor = Color.FromArgb(230, 126, 34);
            lblSoloLectura.Location = new Point(20, 618);
            lblSoloLectura.Size = new Size(320, 40);
            lblSoloLectura.Text = "";
            lblSoloLectura.TabIndex = 15;
            lblSoloLectura.Name = "lblSoloLectura";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // FrmHospedaje
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            // 
            // FrmHospedaje
            // 
            Controls.Add(pnlTabla);
            Controls.Add(pnlAcciones);
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Text = "Hospedaje";
            Load += FrmHospedaje_Load;
            Name = "FrmHospedaje";
            pnlTabla.ResumeLayout(false);
            pnlTabla.PerformLayout();
            pnlServicios.ResumeLayout(false);
            pnlServicios.PerformLayout();
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlAcciones.ResumeLayout(false);
            pnlAcciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHospedajes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTabla;
        private DataGridView dgvHospedajes;
        private Panel pnlServicios;
        private DataGridView dgvServicios;
        private Label lblTotalServicios;
        private Label lblTituloServicios;
        private Panel pnlSuperior;
        private Label lblMostrar;
        private ComboBox cboFiltro;
        private Panel pnlAcciones;
        private Label lblPaso1;
        private Label lblReservacion;
        private ComboBox cboReservacion;
        private Button btnCheckIn;
        private Label lblPaso2;
        private Label lblServicio;
        private ComboBox cboServicio;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Button btnAgregarServicio;
        private Button btnQuitarServicio;
        private Label lblPaso3;
        private Label lblInfoCheckOut;
        private Button btnCheckOut;
        private Button btnAnular;
        private Label lblSoloLectura;
        private ErrorProvider errorProvider;
    }
}
