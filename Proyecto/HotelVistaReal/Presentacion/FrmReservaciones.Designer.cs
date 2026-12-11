namespace HotelVistaReal.Presentacion
{
    partial class FrmReservaciones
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
            dgvReservaciones = new DataGridView();
            pnlSuperior = new Panel();
            lblFiltro = new Label();
            cboFiltro = new ComboBox();
            pnlFormulario = new Panel();
            lblTitulo = new Label();
            lblCliente = new Label();
            cboCliente = new ComboBox();
            lblEntrada = new Label();
            dtpEntrada = new DateTimePicker();
            lblSalida = new Label();
            dtpSalida = new DateTimePicker();
            lblHuespedes = new Label();
            nudHuespedes = new NumericUpDown();
            btnBuscarHabitaciones = new Button();
            lblHabitacion = new Label();
            cboHabitacion = new ComboBox();
            lblCosto = new Label();
            btnReservar = new Button();
            btnModificar = new Button();
            btnCancelar = new Button();
            btnLimpiar = new Button();
            lblSoloLectura = new Label();
            errorProvider = new ErrorProvider(components);
            pnlTabla.SuspendLayout();
            pnlSuperior.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservaciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHuespedes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlTabla
            // 
            pnlTabla.Controls.Add(dgvReservaciones);
            pnlTabla.Controls.Add(pnlSuperior);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Padding = new Padding(15);
            pnlTabla.Size = new Size(760, 680);
            pnlTabla.TabIndex = 0;
            pnlTabla.Name = "pnlTabla";
            // 
            // dgvReservaciones
            // 
            dgvReservaciones.AllowUserToAddRows = false;
            dgvReservaciones.AllowUserToDeleteRows = false;
            dgvReservaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservaciones.BackgroundColor = Color.White;
            dgvReservaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservaciones.Dock = DockStyle.Fill;
            dgvReservaciones.MultiSelect = false;
            dgvReservaciones.ReadOnly = true;
            dgvReservaciones.RowHeadersVisible = false;
            dgvReservaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservaciones.TabIndex = 0;
            dgvReservaciones.Name = "dgvReservaciones";
            dgvReservaciones.CellClick += dgvReservaciones_CellClick;
            // 
            // pnlSuperior
            // 
            pnlSuperior.Controls.Add(lblFiltro);
            pnlSuperior.Controls.Add(cboFiltro);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Size = new Size(760, 50);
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
            cboFiltro.Items.AddRange(new object[] { "Todas", "Activa", "Completada", "Cancelada" });
            cboFiltro.Location = new Point(150, 8);
            cboFiltro.Size = new Size(200, 28);
            cboFiltro.SelectedIndex = 0;
            cboFiltro.TabIndex = 1;
            cboFiltro.Name = "cboFiltro";
            cboFiltro.SelectedIndexChanged += cboFiltro_SelectedIndexChanged;
            // 
            // pnlFormulario
            // 
            pnlFormulario.Controls.Add(lblTitulo);
            pnlFormulario.Controls.Add(lblCliente);
            pnlFormulario.Controls.Add(cboCliente);
            pnlFormulario.Controls.Add(lblEntrada);
            pnlFormulario.Controls.Add(dtpEntrada);
            pnlFormulario.Controls.Add(lblSalida);
            pnlFormulario.Controls.Add(dtpSalida);
            pnlFormulario.Controls.Add(lblHuespedes);
            pnlFormulario.Controls.Add(nudHuespedes);
            pnlFormulario.Controls.Add(btnBuscarHabitaciones);
            pnlFormulario.Controls.Add(lblHabitacion);
            pnlFormulario.Controls.Add(cboHabitacion);
            pnlFormulario.Controls.Add(lblCosto);
            pnlFormulario.Controls.Add(btnReservar);
            pnlFormulario.Controls.Add(btnModificar);
            pnlFormulario.Controls.Add(btnCancelar);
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
            lblTitulo.Text = "Nueva reservación";
            lblTitulo.TabIndex = 0;
            lblTitulo.Name = "lblTitulo";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9.5F);
            lblCliente.ForeColor = Color.FromArgb(60, 60, 60);
            lblCliente.Location = new Point(20, 60);
            lblCliente.Text = "Cliente *";
            lblCliente.TabIndex = 1;
            lblCliente.Name = "lblCliente";
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Font = new Font("Segoe UI", 10.5F);
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(20, 84);
            cboCliente.Size = new Size(290, 28);
            cboCliente.TabIndex = 2;
            cboCliente.Name = "cboCliente";
            // 
            // lblEntrada
            // 
            lblEntrada.AutoSize = true;
            lblEntrada.Font = new Font("Segoe UI", 9.5F);
            lblEntrada.ForeColor = Color.FromArgb(60, 60, 60);
            lblEntrada.Location = new Point(20, 124);
            lblEntrada.Text = "Fecha de entrada";
            lblEntrada.TabIndex = 3;
            lblEntrada.Name = "lblEntrada";
            // 
            // dtpEntrada
            // 
            dtpEntrada.Font = new Font("Segoe UI", 10.5F);
            dtpEntrada.Format = DateTimePickerFormat.Short;
            dtpEntrada.Location = new Point(20, 148);
            dtpEntrada.Size = new Size(290, 27);
            dtpEntrada.TabIndex = 4;
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.ValueChanged += dtpEntrada_ValueChanged;
            // 
            // lblSalida
            // 
            lblSalida.AutoSize = true;
            lblSalida.Font = new Font("Segoe UI", 9.5F);
            lblSalida.ForeColor = Color.FromArgb(60, 60, 60);
            lblSalida.Location = new Point(20, 188);
            lblSalida.Text = "Fecha de salida";
            lblSalida.TabIndex = 5;
            lblSalida.Name = "lblSalida";
            // 
            // dtpSalida
            // 
            dtpSalida.Font = new Font("Segoe UI", 10.5F);
            dtpSalida.Format = DateTimePickerFormat.Short;
            dtpSalida.Location = new Point(20, 212);
            dtpSalida.Size = new Size(290, 27);
            dtpSalida.TabIndex = 6;
            dtpSalida.Name = "dtpSalida";
            dtpSalida.ValueChanged += CambioDeDatos;
            // 
            // lblHuespedes
            // 
            lblHuespedes.AutoSize = true;
            lblHuespedes.Font = new Font("Segoe UI", 9.5F);
            lblHuespedes.ForeColor = Color.FromArgb(60, 60, 60);
            lblHuespedes.Location = new Point(20, 252);
            lblHuespedes.Text = "Cantidad de huéspedes";
            lblHuespedes.TabIndex = 7;
            lblHuespedes.Name = "lblHuespedes";
            // 
            // nudHuespedes
            // 
            nudHuespedes.Font = new Font("Segoe UI", 10.5F);
            nudHuespedes.Location = new Point(20, 276);
            nudHuespedes.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudHuespedes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudHuespedes.Size = new Size(290, 27);
            nudHuespedes.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudHuespedes.TabIndex = 8;
            nudHuespedes.Name = "nudHuespedes";
            nudHuespedes.ValueChanged += CambioDeDatos;
            // 
            // btnBuscarHabitaciones
            // 
            btnBuscarHabitaciones.BackColor = Color.FromArgb(230, 126, 34);
            btnBuscarHabitaciones.Cursor = Cursors.Hand;
            btnBuscarHabitaciones.FlatAppearance.BorderSize = 0;
            btnBuscarHabitaciones.FlatStyle = FlatStyle.Flat;
            btnBuscarHabitaciones.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBuscarHabitaciones.ForeColor = Color.White;
            btnBuscarHabitaciones.Location = new Point(20, 320);
            btnBuscarHabitaciones.Size = new Size(290, 38);
            btnBuscarHabitaciones.Text = "Buscar habitaciones disponibles";
            btnBuscarHabitaciones.UseVisualStyleBackColor = false;
            btnBuscarHabitaciones.TabIndex = 9;
            btnBuscarHabitaciones.Name = "btnBuscarHabitaciones";
            btnBuscarHabitaciones.Click += btnBuscarHabitaciones_Click;
            // 
            // lblHabitacion
            // 
            lblHabitacion.AutoSize = true;
            lblHabitacion.Font = new Font("Segoe UI", 9.5F);
            lblHabitacion.ForeColor = Color.FromArgb(60, 60, 60);
            lblHabitacion.Location = new Point(20, 372);
            lblHabitacion.Text = "Habitación disponible *";
            lblHabitacion.TabIndex = 10;
            lblHabitacion.Name = "lblHabitacion";
            // 
            // cboHabitacion
            // 
            cboHabitacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHabitacion.Font = new Font("Segoe UI", 10.5F);
            cboHabitacion.FormattingEnabled = true;
            cboHabitacion.Location = new Point(20, 396);
            cboHabitacion.Size = new Size(290, 28);
            cboHabitacion.TabIndex = 11;
            cboHabitacion.Name = "cboHabitacion";
            cboHabitacion.SelectedIndexChanged += cboHabitacion_SelectedIndexChanged;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = false;
            lblCosto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCosto.ForeColor = Color.FromArgb(31, 78, 121);
            lblCosto.Location = new Point(20, 434);
            lblCosto.Size = new Size(290, 40);
            lblCosto.Text = "";
            lblCosto.TabIndex = 12;
            lblCosto.Name = "lblCosto";
            // 
            // btnReservar
            // 
            btnReservar.BackColor = Color.FromArgb(39, 130, 70);
            btnReservar.Cursor = Cursors.Hand;
            btnReservar.FlatAppearance.BorderSize = 0;
            btnReservar.FlatStyle = FlatStyle.Flat;
            btnReservar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReservar.ForeColor = Color.White;
            btnReservar.Location = new Point(20, 482);
            btnReservar.Size = new Size(140, 38);
            btnReservar.Text = "Reservar";
            btnReservar.UseVisualStyleBackColor = false;
            btnReservar.TabIndex = 13;
            btnReservar.Name = "btnReservar";
            btnReservar.Click += btnReservar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(31, 78, 121);
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.FlatAppearance.BorderSize = 0;
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(170, 482);
            btnModificar.Size = new Size(140, 38);
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.TabIndex = 14;
            btnModificar.Name = "btnModificar";
            btnModificar.Click += btnModificar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(192, 57, 43);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(20, 528);
            btnCancelar.Size = new Size(140, 38);
            btnCancelar.Text = "Cancelar reserva";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.TabIndex = 15;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(170, 528);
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
            lblSoloLectura.Location = new Point(20, 576);
            lblSoloLectura.Size = new Size(290, 40);
            lblSoloLectura.Text = "";
            lblSoloLectura.TabIndex = 17;
            lblSoloLectura.Name = "lblSoloLectura";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // FrmReservaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            // 
            // FrmReservaciones
            // 
            Controls.Add(pnlTabla);
            Controls.Add(pnlFormulario);
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Text = "Reservaciones";
            Load += FrmReservaciones_Load;
            Name = "FrmReservaciones";
            pnlTabla.ResumeLayout(false);
            pnlTabla.PerformLayout();
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservaciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHuespedes).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTabla;
        private DataGridView dgvReservaciones;
        private Panel pnlSuperior;
        private Label lblFiltro;
        private ComboBox cboFiltro;
        private Panel pnlFormulario;
        private Label lblTitulo;
        private Label lblCliente;
        private ComboBox cboCliente;
        private Label lblEntrada;
        private DateTimePicker dtpEntrada;
        private Label lblSalida;
        private DateTimePicker dtpSalida;
        private Label lblHuespedes;
        private NumericUpDown nudHuespedes;
        private Button btnBuscarHabitaciones;
        private Label lblHabitacion;
        private ComboBox cboHabitacion;
        private Label lblCosto;
        private Button btnReservar;
        private Button btnModificar;
        private Button btnCancelar;
        private Button btnLimpiar;
        private Label lblSoloLectura;
        private ErrorProvider errorProvider;
    }
}
