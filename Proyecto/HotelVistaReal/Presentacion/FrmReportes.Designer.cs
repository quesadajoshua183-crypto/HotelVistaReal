namespace HotelVistaReal.Presentacion
{
    partial class FrmReportes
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
            dgvFacturas = new DataGridView();
            lblResumen = new Label();
            pnlFiltros = new Panel();
            lblTitulo = new Label();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            btnGenerar = new Button();
            btnExcel = new Button();
            btnPdf = new Button();
            btnRespaldo = new Button();
            pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            SuspendLayout();
            // 
            // dgvFacturas
            // 
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.AllowUserToDeleteRows = false;
            dgvFacturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFacturas.BackgroundColor = Color.White;
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.Dock = DockStyle.Fill;
            dgvFacturas.MultiSelect = false;
            dgvFacturas.ReadOnly = true;
            dgvFacturas.RowHeadersVisible = false;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.TabIndex = 0;
            dgvFacturas.Name = "dgvFacturas";
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = false;
            lblResumen.Dock = DockStyle.Bottom;
            lblResumen.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblResumen.ForeColor = Color.FromArgb(31, 78, 121);
            lblResumen.Size = new Size(1060, 40);
            lblResumen.TextAlign = ContentAlignment.MiddleRight;
            lblResumen.TabIndex = 1;
            lblResumen.Name = "lblResumen";
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(lblTitulo);
            pnlFiltros.Controls.Add(lblDesde);
            pnlFiltros.Controls.Add(dtpDesde);
            pnlFiltros.Controls.Add(lblHasta);
            pnlFiltros.Controls.Add(dtpHasta);
            pnlFiltros.Controls.Add(btnGenerar);
            pnlFiltros.Controls.Add(btnExcel);
            pnlFiltros.Controls.Add(btnPdf);
            pnlFiltros.Controls.Add(btnRespaldo);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Size = new Size(1060, 100);
            pnlFiltros.TabIndex = 2;
            pnlFiltros.Name = "pnlFiltros";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Text = "Reporte de facturación por fechas";
            lblTitulo.TabIndex = 0;
            lblTitulo.Name = "lblTitulo";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 9.5F);
            lblDesde.ForeColor = Color.FromArgb(60, 60, 60);
            lblDesde.Location = new Point(0, 54);
            lblDesde.Text = "Desde:";
            lblDesde.TabIndex = 1;
            lblDesde.Name = "lblDesde";
            // 
            // dtpDesde
            // 
            dtpDesde.Font = new Font("Segoe UI", 10.5F);
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(60, 48);
            dtpDesde.Size = new Size(150, 27);
            dtpDesde.TabIndex = 2;
            dtpDesde.Name = "dtpDesde";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 9.5F);
            lblHasta.ForeColor = Color.FromArgb(60, 60, 60);
            lblHasta.Location = new Point(230, 54);
            lblHasta.Text = "Hasta:";
            lblHasta.TabIndex = 3;
            lblHasta.Name = "lblHasta";
            // 
            // dtpHasta
            // 
            dtpHasta.Font = new Font("Segoe UI", 10.5F);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(285, 48);
            dtpHasta.Size = new Size(150, 27);
            dtpHasta.TabIndex = 4;
            dtpHasta.Name = "dtpHasta";
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.FromArgb(31, 78, 121);
            btnGenerar.Cursor = Cursors.Hand;
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(460, 42);
            btnGenerar.Size = new Size(160, 38);
            btnGenerar.Text = "Generar reporte";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.TabIndex = 5;
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Click += btnGenerar_Click;
            // 
            // btnExcel
            // 
            btnExcel.BackColor = Color.FromArgb(39, 130, 70);
            btnExcel.Cursor = Cursors.Hand;
            btnExcel.FlatAppearance.BorderSize = 0;
            btnExcel.FlatStyle = FlatStyle.Flat;
            btnExcel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExcel.ForeColor = Color.White;
            btnExcel.Location = new Point(630, 42);
            btnExcel.Size = new Size(160, 38);
            btnExcel.Text = "Exportar a Excel";
            btnExcel.UseVisualStyleBackColor = false;
            btnExcel.TabIndex = 6;
            btnExcel.Name = "btnExcel";
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPdf
            // 
            btnPdf.BackColor = Color.FromArgb(192, 57, 43);
            btnPdf.Cursor = Cursors.Hand;
            btnPdf.FlatAppearance.BorderSize = 0;
            btnPdf.FlatStyle = FlatStyle.Flat;
            btnPdf.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPdf.ForeColor = Color.White;
            btnPdf.Location = new Point(800, 42);
            btnPdf.Size = new Size(160, 38);
            btnPdf.Text = "Exportar a PDF";
            btnPdf.UseVisualStyleBackColor = false;
            btnPdf.TabIndex = 7;
            btnPdf.Name = "btnPdf";
            btnPdf.Click += btnPdf_Click;
            // 
            // btnRespaldo
            // 
            btnRespaldo.BackColor = Color.FromArgb(108, 117, 125);
            btnRespaldo.Cursor = Cursors.Hand;
            btnRespaldo.FlatAppearance.BorderSize = 0;
            btnRespaldo.FlatStyle = FlatStyle.Flat;
            btnRespaldo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRespaldo.ForeColor = Color.White;
            btnRespaldo.Location = new Point(970, 42);
            btnRespaldo.Size = new Size(250, 38);
            btnRespaldo.Text = "Respaldo JSON de habitaciones";
            btnRespaldo.UseVisualStyleBackColor = false;
            btnRespaldo.TabIndex = 8;
            btnRespaldo.Name = "btnRespaldo";
            btnRespaldo.Click += btnRespaldo_Click;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            // 
            // FrmReportes
            // 
            Controls.Add(dgvFacturas);
            Controls.Add(lblResumen);
            Controls.Add(pnlFiltros);
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Padding = new Padding(20);
            Text = "Reportes";
            Load += FrmReportes_Load;
            Name = "FrmReportes";
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFacturas;
        private Label lblResumen;
        private Panel pnlFiltros;
        private Label lblTitulo;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Button btnGenerar;
        private Button btnExcel;
        private Button btnPdf;
        private Button btnRespaldo;
    }
}
