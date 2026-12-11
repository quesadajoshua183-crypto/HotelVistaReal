namespace HotelVistaReal.Presentacion
{
    // Colores y métodos de ayuda para que todos los formularios tengan el mismo aspecto
    public static class Estilo
    {
        public static readonly Color Principal = Color.FromArgb(31, 78, 121);
        public static readonly Color Fondo = Color.FromArgb(244, 246, 249);
        public static readonly Color Exito = Color.FromArgb(39, 130, 70);
        public static readonly Color Alerta = Color.FromArgb(230, 126, 34);
        public static readonly Color Peligro = Color.FromArgb(192, 57, 43);
        public static readonly Color Neutro = Color.FromArgb(108, 117, 125);

        public static Label CrearEtiqueta(string texto, int x, int y)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Location = new Point(x, y);
            etiqueta.AutoSize = true;
            etiqueta.Font = new Font("Segoe UI", 9.5F);
            etiqueta.ForeColor = Color.FromArgb(60, 60, 60);
            return etiqueta;
        }

        public static TextBox CrearCaja(int x, int y, int ancho)
        {
            TextBox caja = new TextBox();
            caja.Location = new Point(x, y);
            caja.Width = ancho;
            caja.Font = new Font("Segoe UI", 10.5F);
            return caja;
        }

        public static ComboBox CrearLista(int x, int y, int ancho, string[] opciones)
        {
            ComboBox lista = new ComboBox();
            lista.Location = new Point(x, y);
            lista.Width = ancho;
            lista.Font = new Font("Segoe UI", 10.5F);
            lista.DropDownStyle = ComboBoxStyle.DropDownList;
            lista.Items.AddRange(opciones);
            return lista;
        }

        public static Button CrearBoton(string texto, int x, int y, int ancho, Color color)
        {
            Button boton = new Button();
            boton.Text = texto;
            boton.Location = new Point(x, y);
            boton.Size = new Size(ancho, 38);
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.BackColor = color;
            boton.ForeColor = Color.White;
            boton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;
            return boton;
        }

        // Convierte los errores técnicos de conexión en un mensaje claro para el usuario
        public static string TextoError(Exception ex)
        {
            if (ex is FileNotFoundException)
            {
                return "No se encontró el archivo config.json. Verifique que esté junto al programa.";
            }

            if (ex is Microsoft.Data.SqlClient.SqlException)
            {
                int numero = ((Microsoft.Data.SqlClient.SqlException)ex).Number;
                int[] erroresConexion = { -1, 2, 53, 40, 233, 10060, 10061, 4060, 18456 };

                if (Array.IndexOf(erroresConexion, numero) >= 0)
                {
                    return "No se pudo conectar a la base de datos.\nVerifique que SQL Server esté encendido y que la cadena de conexión de config.json sea correcta.";
                }
            }

            return ex.Message;
        }

        public static void ConfigurarTabla(DataGridView tabla)
        {
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.MultiSelect = false;
            tabla.RowHeadersVisible = false;
            tabla.BackgroundColor = Color.White;
            tabla.BorderStyle = BorderStyle.None;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.EnableHeadersVisualStyles = false;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Principal;
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = 36;
            tabla.RowTemplate.Height = 30;
            tabla.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(190, 215, 240);
            tabla.DefaultCellStyle.SelectionForeColor = Color.Black;
        }
    }
}
