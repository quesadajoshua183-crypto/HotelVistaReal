namespace HotelVistaReal.Presentacion
{
    partial class FrmDashboard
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
            tblGraficos = new TableLayoutPanel();
            pnlIngresos = new PanelGrafico();
            pnlEstados = new PanelGrafico();
            tblTarjetas = new TableLayoutPanel();
            pnlTarjetaDisponibles = new Panel();
            lblDisponibles = new Label();
            lblNombreDisponibles = new Label();
            franjaDisponibles = new Panel();
            pnlTarjetaOcupacion = new Panel();
            lblOcupacion = new Label();
            lblNombreOcupacion = new Label();
            franjaOcupacion = new Panel();
            pnlTarjetaReservaciones = new Panel();
            lblReservaciones = new Label();
            lblNombreReservaciones = new Label();
            franjaReservaciones = new Panel();
            pnlTarjetaIngresosMes = new Panel();
            lblIngresosMes = new Label();
            lblNombreIngresosMes = new Label();
            franjaIngresosMes = new Panel();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            btnActualizar = new Button();
            tblGraficos.SuspendLayout();
            tblTarjetas.SuspendLayout();
            pnlTarjetaDisponibles.SuspendLayout();
            pnlTarjetaOcupacion.SuspendLayout();
            pnlTarjetaReservaciones.SuspendLayout();
            pnlTarjetaIngresosMes.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // tblGraficos
            // 
            tblGraficos.ColumnCount = 2;
            tblGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tblGraficos.Controls.Add(pnlIngresos, 0, 0);
            tblGraficos.Controls.Add(pnlEstados, 1, 0);
            tblGraficos.Dock = DockStyle.Fill;
            tblGraficos.Location = new Point(0, 200);
            tblGraficos.Name = "tblGraficos";
            tblGraficos.Padding = new Padding(12, 0, 12, 12);
            tblGraficos.RowCount = 1;
            tblGraficos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblGraficos.Size = new Size(1100, 480);
            tblGraficos.TabIndex = 0;
            // 
            // pnlIngresos
            // 
            pnlIngresos.BackColor = Color.White;
            pnlIngresos.Dock = DockStyle.Fill;
            pnlIngresos.Location = new Point(20, 8);
            pnlIngresos.Margin = new Padding(8);
            pnlIngresos.Name = "pnlIngresos";
            pnlIngresos.Size = new Size(575, 452);
            pnlIngresos.TabIndex = 0;
            pnlIngresos.Paint += pnlIngresos_Paint;
            // 
            // pnlEstados
            // 
            pnlEstados.BackColor = Color.White;
            pnlEstados.Dock = DockStyle.Fill;
            pnlEstados.Location = new Point(611, 8);
            pnlEstados.Margin = new Padding(8);
            pnlEstados.Name = "pnlEstados";
            pnlEstados.Size = new Size(469, 452);
            pnlEstados.TabIndex = 1;
            pnlEstados.Paint += pnlEstados_Paint;
            // 
            // tblTarjetas
            // 
            tblTarjetas.ColumnCount = 4;
            tblTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblTarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblTarjetas.Controls.Add(pnlTarjetaDisponibles, 0, 0);
            tblTarjetas.Controls.Add(pnlTarjetaOcupacion, 1, 0);
            tblTarjetas.Controls.Add(pnlTarjetaReservaciones, 2, 0);
            tblTarjetas.Controls.Add(pnlTarjetaIngresosMes, 3, 0);
            tblTarjetas.Dock = DockStyle.Top;
            tblTarjetas.Location = new Point(0, 60);
            tblTarjetas.Name = "tblTarjetas";
            tblTarjetas.Padding = new Padding(12, 0, 12, 0);
            tblTarjetas.RowCount = 1;
            tblTarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTarjetas.Size = new Size(1100, 140);
            tblTarjetas.TabIndex = 1;
            // 
            // pnlTarjetaDisponibles
            // 
            pnlTarjetaDisponibles.BackColor = Color.White;
            pnlTarjetaDisponibles.Controls.Add(lblDisponibles);
            pnlTarjetaDisponibles.Controls.Add(lblNombreDisponibles);
            pnlTarjetaDisponibles.Controls.Add(franjaDisponibles);
            pnlTarjetaDisponibles.Dock = DockStyle.Fill;
            pnlTarjetaDisponibles.Location = new Point(20, 8);
            pnlTarjetaDisponibles.Margin = new Padding(8);
            pnlTarjetaDisponibles.Name = "pnlTarjetaDisponibles";
            pnlTarjetaDisponibles.Size = new Size(253, 124);
            pnlTarjetaDisponibles.TabIndex = 0;
            pnlTarjetaDisponibles.Paint += pnlTarjetaDisponibles_Paint;
            // 
            // lblDisponibles
            // 
            lblDisponibles.AutoSize = true;
            lblDisponibles.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblDisponibles.ForeColor = Color.FromArgb(39, 130, 70);
            lblDisponibles.Location = new Point(24, 25);
            lblDisponibles.Name = "lblDisponibles";
            lblDisponibles.Size = new Size(33, 45);
            lblDisponibles.TabIndex = 0;
            lblDisponibles.Text = "-";
            // 
            // lblNombreDisponibles
            // 
            lblNombreDisponibles.AutoSize = true;
            lblNombreDisponibles.Font = new Font("Segoe UI", 10F);
            lblNombreDisponibles.ForeColor = Color.FromArgb(108, 117, 125);
            lblNombreDisponibles.Location = new Point(26, 85);
            lblNombreDisponibles.Name = "lblNombreDisponibles";
            lblNombreDisponibles.Size = new Size(159, 19);
            lblNombreDisponibles.TabIndex = 1;
            lblNombreDisponibles.Text = "Habitaciones disponibles";
            // 
            // franjaDisponibles
            // 
            franjaDisponibles.BackColor = Color.FromArgb(39, 130, 70);
            franjaDisponibles.Dock = DockStyle.Left;
            franjaDisponibles.Location = new Point(0, 0);
            franjaDisponibles.Name = "franjaDisponibles";
            franjaDisponibles.Size = new Size(8, 124);
            franjaDisponibles.TabIndex = 2;
            // 
            // pnlTarjetaOcupacion
            // 
            pnlTarjetaOcupacion.BackColor = Color.White;
            pnlTarjetaOcupacion.Controls.Add(lblOcupacion);
            pnlTarjetaOcupacion.Controls.Add(lblNombreOcupacion);
            pnlTarjetaOcupacion.Controls.Add(franjaOcupacion);
            pnlTarjetaOcupacion.Dock = DockStyle.Fill;
            pnlTarjetaOcupacion.Location = new Point(289, 8);
            pnlTarjetaOcupacion.Margin = new Padding(8);
            pnlTarjetaOcupacion.Name = "pnlTarjetaOcupacion";
            pnlTarjetaOcupacion.Size = new Size(253, 124);
            pnlTarjetaOcupacion.TabIndex = 1;
            // 
            // lblOcupacion
            // 
            lblOcupacion.AutoSize = true;
            lblOcupacion.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblOcupacion.ForeColor = Color.FromArgb(230, 126, 34);
            lblOcupacion.Location = new Point(24, 25);
            lblOcupacion.Name = "lblOcupacion";
            lblOcupacion.Size = new Size(33, 45);
            lblOcupacion.TabIndex = 0;
            lblOcupacion.Text = "-";
            // 
            // lblNombreOcupacion
            // 
            lblNombreOcupacion.AutoSize = true;
            lblNombreOcupacion.Font = new Font("Segoe UI", 10F);
            lblNombreOcupacion.ForeColor = Color.FromArgb(108, 117, 125);
            lblNombreOcupacion.Location = new Point(26, 85);
            lblNombreOcupacion.Name = "lblNombreOcupacion";
            lblNombreOcupacion.Size = new Size(114, 19);
            lblNombreOcupacion.TabIndex = 1;
            lblNombreOcupacion.Text = "Ocupación actual";
            // 
            // franjaOcupacion
            // 
            franjaOcupacion.BackColor = Color.FromArgb(230, 126, 34);
            franjaOcupacion.Dock = DockStyle.Left;
            franjaOcupacion.Location = new Point(0, 0);
            franjaOcupacion.Name = "franjaOcupacion";
            franjaOcupacion.Size = new Size(8, 124);
            franjaOcupacion.TabIndex = 2;
            // 
            // pnlTarjetaReservaciones
            // 
            pnlTarjetaReservaciones.BackColor = Color.White;
            pnlTarjetaReservaciones.Controls.Add(lblReservaciones);
            pnlTarjetaReservaciones.Controls.Add(lblNombreReservaciones);
            pnlTarjetaReservaciones.Controls.Add(franjaReservaciones);
            pnlTarjetaReservaciones.Dock = DockStyle.Fill;
            pnlTarjetaReservaciones.Location = new Point(558, 8);
            pnlTarjetaReservaciones.Margin = new Padding(8);
            pnlTarjetaReservaciones.Name = "pnlTarjetaReservaciones";
            pnlTarjetaReservaciones.Size = new Size(253, 124);
            pnlTarjetaReservaciones.TabIndex = 2;
            // 
            // lblReservaciones
            // 
            lblReservaciones.AutoSize = true;
            lblReservaciones.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblReservaciones.ForeColor = Color.FromArgb(31, 78, 121);
            lblReservaciones.Location = new Point(24, 25);
            lblReservaciones.Name = "lblReservaciones";
            lblReservaciones.Size = new Size(33, 45);
            lblReservaciones.TabIndex = 0;
            lblReservaciones.Text = "-";
            // 
            // lblNombreReservaciones
            // 
            lblNombreReservaciones.AutoSize = true;
            lblNombreReservaciones.Font = new Font("Segoe UI", 10F);
            lblNombreReservaciones.ForeColor = Color.FromArgb(108, 117, 125);
            lblNombreReservaciones.Location = new Point(26, 85);
            lblNombreReservaciones.Name = "lblNombreReservaciones";
            lblNombreReservaciones.Size = new Size(139, 19);
            lblNombreReservaciones.TabIndex = 1;
            lblNombreReservaciones.Text = "Reservaciones activas";
            // 
            // franjaReservaciones
            // 
            franjaReservaciones.BackColor = Color.FromArgb(31, 78, 121);
            franjaReservaciones.Dock = DockStyle.Left;
            franjaReservaciones.Location = new Point(0, 0);
            franjaReservaciones.Name = "franjaReservaciones";
            franjaReservaciones.Size = new Size(8, 124);
            franjaReservaciones.TabIndex = 2;
            // 
            // pnlTarjetaIngresosMes
            // 
            pnlTarjetaIngresosMes.BackColor = Color.White;
            pnlTarjetaIngresosMes.Controls.Add(lblIngresosMes);
            pnlTarjetaIngresosMes.Controls.Add(lblNombreIngresosMes);
            pnlTarjetaIngresosMes.Controls.Add(franjaIngresosMes);
            pnlTarjetaIngresosMes.Dock = DockStyle.Fill;
            pnlTarjetaIngresosMes.Location = new Point(827, 8);
            pnlTarjetaIngresosMes.Margin = new Padding(8);
            pnlTarjetaIngresosMes.Name = "pnlTarjetaIngresosMes";
            pnlTarjetaIngresosMes.Size = new Size(253, 124);
            pnlTarjetaIngresosMes.TabIndex = 3;
            // 
            // lblIngresosMes
            // 
            lblIngresosMes.AutoSize = true;
            lblIngresosMes.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblIngresosMes.ForeColor = Color.FromArgb(192, 57, 43);
            lblIngresosMes.Location = new Point(24, 25);
            lblIngresosMes.Name = "lblIngresosMes";
            lblIngresosMes.Size = new Size(33, 45);
            lblIngresosMes.TabIndex = 0;
            lblIngresosMes.Text = "-";
            // 
            // lblNombreIngresosMes
            // 
            lblNombreIngresosMes.AutoSize = true;
            lblNombreIngresosMes.Font = new Font("Segoe UI", 10F);
            lblNombreIngresosMes.ForeColor = Color.FromArgb(108, 117, 125);
            lblNombreIngresosMes.Location = new Point(26, 85);
            lblNombreIngresosMes.Name = "lblNombreIngresosMes";
            lblNombreIngresosMes.Size = new Size(112, 19);
            lblNombreIngresosMes.TabIndex = 1;
            lblNombreIngresosMes.Text = "Ingresos del mes";
            // 
            // franjaIngresosMes
            // 
            franjaIngresosMes.BackColor = Color.FromArgb(192, 57, 43);
            franjaIngresosMes.Dock = DockStyle.Left;
            franjaIngresosMes.Location = new Point(0, 0);
            franjaIngresosMes.Name = "franjaIngresosMes";
            franjaIngresosMes.Size = new Size(8, 124);
            franjaIngresosMes.TabIndex = 2;
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(btnActualizar);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Padding = new Padding(20, 10, 20, 0);
            pnlEncabezado.Size = new Size(1100, 60);
            pnlEncabezado.TabIndex = 2;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            lblTitulo.Location = new Point(20, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(203, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Resumen del hotel";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(108, 117, 125);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(250, 12);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(130, 38);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(tblGraficos);
            Controls.Add(tblTarjetas);
            Controls.Add(pnlEncabezado);
            Name = "FrmDashboard";
            Text = "Dashboard";
            Load += FrmDashboard_Load;
            tblGraficos.ResumeLayout(false);
            tblTarjetas.ResumeLayout(false);
            pnlTarjetaDisponibles.ResumeLayout(false);
            pnlTarjetaDisponibles.PerformLayout();
            pnlTarjetaOcupacion.ResumeLayout(false);
            pnlTarjetaOcupacion.PerformLayout();
            pnlTarjetaReservaciones.ResumeLayout(false);
            pnlTarjetaReservaciones.PerformLayout();
            pnlTarjetaIngresosMes.ResumeLayout(false);
            pnlTarjetaIngresosMes.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblGraficos;
        private PanelGrafico pnlIngresos;
        private PanelGrafico pnlEstados;
        private TableLayoutPanel tblTarjetas;
        private Panel pnlTarjetaDisponibles;
        private Label lblDisponibles;
        private Label lblNombreDisponibles;
        private Panel franjaDisponibles;
        private Panel pnlTarjetaOcupacion;
        private Label lblOcupacion;
        private Label lblNombreOcupacion;
        private Panel franjaOcupacion;
        private Panel pnlTarjetaReservaciones;
        private Label lblReservaciones;
        private Label lblNombreReservaciones;
        private Panel franjaReservaciones;
        private Panel pnlTarjetaIngresosMes;
        private Label lblIngresosMes;
        private Label lblNombreIngresosMes;
        private Panel franjaIngresosMes;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Button btnActualizar;
    }
}
