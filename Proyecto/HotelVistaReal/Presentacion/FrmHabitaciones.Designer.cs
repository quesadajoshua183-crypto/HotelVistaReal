namespace HotelVistaReal.Presentacion
{
    partial class FrmHabitaciones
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
            dgvHabitaciones = new DataGridView();
            pnlSuperior = new Panel();
            lblFiltro = new Label();
            cboFiltro = new ComboBox();
            lblResumen = new Label();
            pnlFormulario = new Panel();
            lblTitulo = new Label();
            lblNumero = new Label();
            txtNumero = new TextBox();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblCapacidad = new Label();
            nudCapacidad = new NumericUpDown();
            lblTarifa = new Label();
            txtTarifa = new TextBox();
            lblEstado = new Label();
            cboEstado = new ComboBox();
            btnRegistrar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnDisponible = new Button();
            lblNota = new Label();
            lblSoloLectura = new Label();
            errorProvider = new ErrorProvider(components);
            pnlTabla.SuspendLayout();
            pnlSuperior.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHabitaciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlTabla
            // 
            pnlTabla.Controls.Add(dgvHabitaciones);
            pnlTabla.Controls.Add(pnlSuperior);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Padding = new Padding(15);
            pnlTabla.Size = new Size(760, 680);
            pnlTabla.TabIndex = 0;
            pnlTabla.Name = "pnlTabla";
            // 
            // dgvHabitaciones
            // 
            dgvHabitaciones.AllowUserToAddRows = false;
            dgvHabitaciones.AllowUserToDeleteRows = false;
            dgvHabitaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHabitaciones.BackgroundColor = Color.White;
            dgvHabitaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHabitaciones.Dock = DockStyle.Fill;
            dgvHabitaciones.MultiSelect = false;
            dgvHabitaciones.ReadOnly = true;
            dgvHabitaciones.RowHeadersVisible = false;
            dgvHabitaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHabitaciones.TabIndex = 0;
            dgvHabitaciones.Name = "dgvHabitaciones";
            dgvHabitaciones.CellClick += dgvHabitaciones_CellClick;
            // 
            // pnlSuperior
            // 
            pnlSuperior.Controls.Add(lblFiltro);
            pnlSuperior.Controls.Add(cboFiltro);
            pnlSuperior.Controls.Add(lblResumen);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Size = new Size(760, 80);
            pnlSuperior.TabIndex = 1;
            pnlSuperior.Name = "pnlSuperior";
            // 
            // lblFiltro
            // 
            lblFiltro.AutoSize = true;
            lblFiltro.Font = new Font("Segoe UI", 9.5F);
            lblFiltro.ForeColor = Color.FromArgb(60, 60, 60);
            lblFiltro.Location = new Point(0, 14);
            lblFiltro.Text = "Filtrar por estado:";
            lblFiltro.TabIndex = 0;
            lblFiltro.Name = "lblFiltro";
            // 
            // cboFiltro
            // 
            cboFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltro.Font = new Font("Segoe UI", 10.5F);
            cboFiltro.FormattingEnabled = true;
            cboFiltro.Items.AddRange(new object[] { "Todos", "Disponible", "Reservada", "Ocupada", "Limpieza", "Mantenimiento" });
            cboFiltro.Location = new Point(150, 8);
            cboFiltro.Size = new Size(200, 28);
            cboFiltro.SelectedIndex = 0;
            cboFiltro.TabIndex = 1;
            cboFiltro.Name = "cboFiltro";
            cboFiltro.SelectedIndexChanged += cboFiltro_SelectedIndexChanged;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 9.5F);
            lblResumen.ForeColor = Color.FromArgb(60, 60, 60);
            lblResumen.Location = new Point(0, 52);
            lblResumen.Text = "";
            lblResumen.TabIndex = 2;
            lblResumen.Name = "lblResumen";
            // 
            // pnlFormulario
            // 
            pnlFormulario.Controls.Add(lblTitulo);
            pnlFormulario.Controls.Add(lblNumero);
            pnlFormulario.Controls.Add(txtNumero);
            pnlFormulario.Controls.Add(lblTipo);
            pnlFormulario.Controls.Add(cboTipo);
            pnlFormulario.Controls.Add(lblCapacidad);
            pnlFormulario.Controls.Add(nudCapacidad);
            pnlFormulario.Controls.Add(lblTarifa);
            pnlFormulario.Controls.Add(txtTarifa);
            pnlFormulario.Controls.Add(lblEstado);
            pnlFormulario.Controls.Add(cboEstado);
            pnlFormulario.Controls.Add(btnRegistrar);
            pnlFormulario.Controls.Add(btnModificar);
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Controls.Add(btnDisponible);
            pnlFormulario.Controls.Add(lblNota);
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
            lblTitulo.Text = "Datos de la habitación";
            lblTitulo.TabIndex = 0;
            lblTitulo.Name = "lblTitulo";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Font = new Font("Segoe UI", 9.5F);
            lblNumero.ForeColor = Color.FromArgb(60, 60, 60);
            lblNumero.Location = new Point(20, 60);
            lblNumero.Text = "Número de habitación *";
            lblNumero.TabIndex = 1;
            lblNumero.Name = "lblNumero";
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Segoe UI", 10.5F);
            txtNumero.Location = new Point(20, 84);
            txtNumero.Size = new Size(290, 27);
            txtNumero.TabIndex = 2;
            txtNumero.Name = "txtNumero";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9.5F);
            lblTipo.ForeColor = Color.FromArgb(60, 60, 60);
            lblTipo.Location = new Point(20, 124);
            lblTipo.Text = "Tipo *";
            lblTipo.TabIndex = 3;
            lblTipo.Name = "lblTipo";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Font = new Font("Segoe UI", 10.5F);
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Familiar", "Suite" });
            cboTipo.Location = new Point(20, 148);
            cboTipo.Size = new Size(290, 28);
            cboTipo.SelectedIndex = 0;
            cboTipo.TabIndex = 4;
            cboTipo.Name = "cboTipo";
            // 
            // lblCapacidad
            // 
            lblCapacidad.AutoSize = true;
            lblCapacidad.Font = new Font("Segoe UI", 9.5F);
            lblCapacidad.ForeColor = Color.FromArgb(60, 60, 60);
            lblCapacidad.Location = new Point(20, 188);
            lblCapacidad.Text = "Capacidad (personas)";
            lblCapacidad.TabIndex = 5;
            lblCapacidad.Name = "lblCapacidad";
            // 
            // nudCapacidad
            // 
            nudCapacidad.Font = new Font("Segoe UI", 10.5F);
            nudCapacidad.Location = new Point(20, 212);
            nudCapacidad.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudCapacidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCapacidad.Size = new Size(290, 27);
            nudCapacidad.Value = new decimal(new int[] { 2, 0, 0, 0 });
            nudCapacidad.TabIndex = 6;
            nudCapacidad.Name = "nudCapacidad";
            // 
            // lblTarifa
            // 
            lblTarifa.AutoSize = true;
            lblTarifa.Font = new Font("Segoe UI", 9.5F);
            lblTarifa.ForeColor = Color.FromArgb(60, 60, 60);
            lblTarifa.Location = new Point(20, 252);
            lblTarifa.Text = "Tarifa por noche *";
            lblTarifa.TabIndex = 7;
            lblTarifa.Name = "lblTarifa";
            // 
            // txtTarifa
            // 
            txtTarifa.Font = new Font("Segoe UI", 10.5F);
            txtTarifa.Location = new Point(20, 276);
            txtTarifa.Size = new Size(290, 27);
            txtTarifa.TabIndex = 8;
            txtTarifa.Name = "txtTarifa";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9.5F);
            lblEstado.ForeColor = Color.FromArgb(60, 60, 60);
            lblEstado.Location = new Point(20, 316);
            lblEstado.Text = "Estado";
            lblEstado.TabIndex = 9;
            lblEstado.Name = "lblEstado";
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Font = new Font("Segoe UI", 10.5F);
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Disponible", "Reservada", "Ocupada", "Limpieza", "Mantenimiento" });
            cboEstado.Location = new Point(20, 340);
            cboEstado.Size = new Size(290, 28);
            cboEstado.SelectedIndex = 0;
            cboEstado.TabIndex = 10;
            cboEstado.Name = "cboEstado";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(39, 130, 70);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(20, 410);
            btnRegistrar.Size = new Size(140, 38);
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.TabIndex = 11;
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
            btnModificar.Location = new Point(170, 410);
            btnModificar.Size = new Size(140, 38);
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.TabIndex = 12;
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
            btnEliminar.Location = new Point(20, 456);
            btnEliminar.Size = new Size(140, 38);
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.TabIndex = 13;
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
            btnLimpiar.Location = new Point(170, 456);
            btnLimpiar.Size = new Size(140, 38);
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnDisponible
            // 
            btnDisponible.BackColor = Color.FromArgb(230, 126, 34);
            btnDisponible.Cursor = Cursors.Hand;
            btnDisponible.FlatAppearance.BorderSize = 0;
            btnDisponible.FlatStyle = FlatStyle.Flat;
            btnDisponible.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDisponible.ForeColor = Color.White;
            btnDisponible.Location = new Point(20, 502);
            btnDisponible.Size = new Size(290, 38);
            btnDisponible.Text = "Marcar disponible (limpieza lista)";
            btnDisponible.UseVisualStyleBackColor = false;
            btnDisponible.TabIndex = 15;
            btnDisponible.Name = "btnDisponible";
            btnDisponible.Click += btnDisponible_Click;
            // 
            // lblNota
            // 
            lblNota.AutoSize = false;
            lblNota.Font = new Font("Segoe UI", 9.5F);
            lblNota.ForeColor = Color.FromArgb(108, 117, 125);
            lblNota.Location = new Point(20, 552);
            lblNota.Size = new Size(290, 60);
            lblNota.Text = "Una habitación nueva siempre se registra como Disponible. La Suite cobra 15% más por noche.";
            lblNota.TabIndex = 16;
            lblNota.Name = "lblNota";
            // 
            // lblSoloLectura
            // 
            lblSoloLectura.AutoSize = false;
            lblSoloLectura.Font = new Font("Segoe UI", 9.5F);
            lblSoloLectura.ForeColor = Color.FromArgb(230, 126, 34);
            lblSoloLectura.Location = new Point(20, 620);
            lblSoloLectura.Size = new Size(290, 40);
            lblSoloLectura.Text = "";
            lblSoloLectura.TabIndex = 17;
            lblSoloLectura.Name = "lblSoloLectura";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // FrmHabitaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            // 
            // FrmHabitaciones
            // 
            Controls.Add(pnlTabla);
            Controls.Add(pnlFormulario);
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Text = "Habitaciones";
            Load += FrmHabitaciones_Load;
            Name = "FrmHabitaciones";
            pnlTabla.ResumeLayout(false);
            pnlTabla.PerformLayout();
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHabitaciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTabla;
        private DataGridView dgvHabitaciones;
        private Panel pnlSuperior;
        private Label lblFiltro;
        private ComboBox cboFiltro;
        private Label lblResumen;
        private Panel pnlFormulario;
        private Label lblTitulo;
        private Label lblNumero;
        private TextBox txtNumero;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblCapacidad;
        private NumericUpDown nudCapacidad;
        private Label lblTarifa;
        private TextBox txtTarifa;
        private Label lblEstado;
        private ComboBox cboEstado;
        private Button btnRegistrar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnDisponible;
        private Label lblNota;
        private Label lblSoloLectura;
        private ErrorProvider errorProvider;
    }
}
