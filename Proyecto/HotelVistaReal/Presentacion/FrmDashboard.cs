using HotelVistaReal.Negocio;

namespace HotelVistaReal.Presentacion
{
    public partial class FrmDashboard : Form
    {
        private DashboardNegocio negocio = new DashboardNegocio();

        private List<string> etiquetasIngresos = new List<string>();
        private List<decimal> valoresIngresos = new List<decimal>();
        private List<string> etiquetasEstados = new List<string>();
        private List<decimal> valoresEstados = new List<decimal>();

        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                Dictionary<string, int> estados = negocio.HabitacionesPorEstado();
                int total = negocio.TotalHabitaciones();

                int disponibles = estados.ContainsKey("Disponible") ? estados["Disponible"] : 0;
                int ocupadas = estados.ContainsKey("Ocupada") ? estados["Ocupada"] : 0;

                lblDisponibles.Text = disponibles + " de " + total;

                if (total > 0)
                {
                    lblOcupacion.Text = (ocupadas * 100 / total) + " %";
                }
                else
                {
                    lblOcupacion.Text = "0 %";
                }

                lblReservaciones.Text = negocio.ReservacionesActivas().ToString();
                lblIngresosMes.Text = negocio.IngresosDelMes().ToString("N0");

                etiquetasEstados.Clear();
                valoresEstados.Clear();

                foreach (KeyValuePair<string, int> par in estados)
                {
                    etiquetasEstados.Add(par.Key);
                    valoresEstados.Add(par.Value);
                }

                etiquetasIngresos.Clear();
                valoresIngresos.Clear();

                foreach (KeyValuePair<string, decimal> par in negocio.IngresosPorMes(6))
                {
                    etiquetasIngresos.Add(par.Key);
                    valoresIngresos.Add(par.Value);
                }

                pnlIngresos.Invalidate();
                pnlEstados.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el dashboard:\n" + Estilo.TextoError(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlIngresos_Paint(object sender, PaintEventArgs e)
        {
            GraficoBarras.Dibujar(e.Graphics, pnlIngresos.ClientRectangle, "Ingresos de los últimos 6 meses", etiquetasIngresos, valoresIngresos, Estilo.Principal);
        }

        private void pnlEstados_Paint(object sender, PaintEventArgs e)
        {
            GraficoBarras.Dibujar(e.Graphics, pnlEstados.ClientRectangle, "Habitaciones por estado", etiquetasEstados, valoresEstados, Estilo.Exito);
        }

        private void pnlTarjetaDisponibles_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
