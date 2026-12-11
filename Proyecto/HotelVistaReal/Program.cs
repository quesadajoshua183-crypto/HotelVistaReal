using HotelVistaReal.Negocio;
using HotelVistaReal.Presentacion;

namespace HotelVistaReal
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Licencia gratuita de QuestPDF para generar los PDF
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            try
            {
                bool volverAlLogin = true;

                while (volverAlLogin)
                {
                    volverAlLogin = false;

                    FrmLogin login = new FrmLogin();

                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        FrmPrincipal principal = new FrmPrincipal();
                        Application.Run(principal);

                        // Si el usuario cerró sesión, se vuelve a mostrar el login
                        volverAlLogin = principal.CerrarSesionSolicitado;
                        Sesion.CerrarSesion();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo iniciar el sistema:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
