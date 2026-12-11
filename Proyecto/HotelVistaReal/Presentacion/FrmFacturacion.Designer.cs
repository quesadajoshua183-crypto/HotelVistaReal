namespace HotelVistaReal.Presentacion
{
    partial class FrmFacturacion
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
            dgvFacturas = new DataGridView();
            pnlSuperior = new Panel();
            btnExportarPdf = new Button();
            lblTotal = new Label();
            pnlFormulario = new Panel();
            lblTitulo = new Label();
            lblHospedaje = new Label();
            cboHospedaje = new ComboBox();
            lblDescuento = new Label();
            txtDescuento = new TextBox();
            lblResumen = new Label();
            btnGenerar = new Button();
            lblSoloLectura = new Label();
            errorProvider = new ErrorProvider(components);
            pnlTabla.SuspendLayout();
            pnlSuperior.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlTabla
            // 
            pnlTabla.Controls.Add(dgvFacturas);
            pnlTabla.Controls.Add(pnlSuperior);
            pnlTabla.Dock = DockStyle.Fill;
            pnlTabla.Padding = new Padding(15);
            pnlTabla.Size = new Size(760, 680);
            pnlTabla.TabIndex = 0;
            pnlTabla.Name = "pnlTabla";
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
            // pnlSuperior
            // 
            pnlSuperior.Controls.Add(btnExportarPdf);
            pnlSuperior.Controls.Add(lblTotal);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Size = new Size(760, 55);
            pnlSuperior.TabIndex = 1;
            pnlSuperior.Name = "pnlSuperior";
            // 
            // btnExportarPdf
            // 
            btnExportarPdf.BackColor = Color.FromArgb(31, 78, 121);
            btnExportarPdf.Cursor = Cursors.Hand;
            btnExportarPdf.FlatAppearance.BorderSize = 0;
            btnExportarPdf.FlatStyle = FlatStyle.Flat;
            btnExportarPdf.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportarPdf.ForeColor = Color.White;
            btnExportarPdf.Location = new Point(0, 8);
            btnExportarPdf.Size = new Size(230, 38);
            btnExportarPdf.Text = "Exportar factura a PDF";
            btnExportarPdf.UseVisualStyleBackColor = false;
            btnExportarPdf.TabIndex = 0;
            btnExportarPdf.Name = "btnExportarPdf";
            btnExportarPdf.Click += btnExportarPdf_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9.5F);
            lblTotal.ForeColor = Color.FromArgb(60, 60, 60);
            lblTotal.Location = new Point(260, 18);
            lblTotal.Text = "Total facturado: 0.00";
            lblTotal.TabIndex = 1;
            lblTotal.Name = "lblTotal";
            // 
            // pnlFormulario
            // 
            pnlFormulario.Controls.Add(lblTitulo);
            pnlFormulario.Controls.Add(lblHospedaje);
            pnlFormulario.Controls.Add(cboHospedaje);
            pnlFormulario.Controls.Add(lblDescuento);
            pnlFormulario.Controls.Add(txtDescuento);
            pnlFormulario.Controls.Add(lblResumen);
            pnlFormulario.Controls.Add(btnGenerar);
            pnlFormulario.Controls.Add(lblSoloLectura);
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Dock = DockStyle.Left;
            pnlFormulario.Size = new Size(360, 680);
            pnlFormulario.TabIndex = 1;
            pnlFormulario.Name = "pnlFormulario";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Text = "Generar factura";
            lblTitulo.TabIndex = 0;
            lblTitulo.Name = "lblTitulo";
            // 
            // lblHospedaje
            // 
            lblHospedaje.AutoSize = true;
            lblHospedaje.Font = new Font("Segoe UI", 9.5F);
            lblHospedaje.ForeColor = Color.FromArgb(60, 60, 60);
            lblHospedaje.Location = new Point(20, 60);
            lblHospedaje.Text = "Hospedaje finalizado sin factura *";
            lblHospedaje.TabIndex = 1;
            lblHospedaje.Name = "lblHospedaje";
            // 
            // cboHospedaje
            // 
            cboHospedaje.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHospedaje.Font = new Font("Segoe UI", 10.5F);
            cboHospedaje.FormattingEnabled = true;
            cboHospedaje.Location = new Point(20, 84);
            cboHospedaje.Size = new Size(320, 28);
            cboHospedaje.TabIndex = 2;
            cboHospedaje.Name = "cboHospedaje";
            cboHospedaje.SelectedIndexChanged += ActualizarVistaPrevia;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI", 9.5F);
            lblDescuento.ForeColor = Color.FromArgb(60, 60, 60);
            lblDescuento.Location = new Point(20, 124);
            lblDescuento.Text = "Descuento (monto)";
            lblDescuento.TabIndex = 3;
            lblDescuento.Name = "lblDescuento";
            // 
            // txtDescuento
            // 
            txtDescuento.Font = new Font("Segoe UI", 10.5F);
            txtDescuento.Location = new Point(20, 148);
            txtDescuento.Size = new Size(320, 27);
            txtDescuento.Text = "0";
            txtDescuento.TabIndex = 4;
            txtDescuento.Name = "txtDescuento";
            txtDescuento.TextChanged += ActualizarVistaPrevia;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = false;
            lblResumen.Font = new Font("Consolas", 10F);
            lblResumen.ForeColor = Color.FromArgb(40, 40, 40);
            lblResumen.Location = new Point(20, 196);
            lblResumen.Size = new Size(320, 200);
            lblResumen.Text = "";
            lblResumen.TabIndex = 5;
            lblResumen.Name = "lblResumen";
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.FromArgb(39, 130, 70);
            btnGenerar.Cursor = Cursors.Hand;
            btnGenerar.FlatAppearance.BorderSize = 0;
            btnGenerar.FlatStyle = FlatStyle.Flat;
            btnGenerar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(20, 410);
            btnGenerar.Size = new Size(320, 38);
            btnGenerar.Text = "Generar factura";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.TabIndex = 6;
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Click += btnGenerar_Click;
            // 
            // lblSoloLectura
            // 
            lblSoloLectura.AutoSize = false;
            lblSoloLectura.Font = new Font("Segoe UI", 9.5F);
            lblSoloLectura.ForeColor = Color.FromArgb(230, 126, 34);
            lblSoloLectura.Location = new Point(20, 460);
            lblSoloLectura.Size = new Size(320, 40);
            lblSoloLectura.Text = "";
            lblSoloLectura.TabIndex = 7;
            lblSoloLectura.Name = "lblSoloLectura";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // FrmFacturacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            // 
            // FrmFacturacion
            // 
            Controls.Add(pnlTabla);
            Controls.Add(pnlFormulario);
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1100, 680);
            Text = "Facturación";
            Load += FrmFacturacion_Load;
            Name = "FrmFacturacion";
            pnlTabla.ResumeLayout(false);
            pnlTabla.PerformLayout();
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTabla;
        private DataGridView dgvFacturas;
        private Panel pnlSuperior;
        private Button btnExportarPdf;
        private Label lblTotal;
        private Panel pnlFormulario;
        private Label lblTitulo;
        private Label lblHospedaje;
        private ComboBox cboHospedaje;
        private Label lblDescuento;
        private TextBox txtDescuento;
        private Label lblResumen;
        private Button btnGenerar;
        private Label lblSoloLectura;
        private ErrorProvider errorProvider;
    }
}
