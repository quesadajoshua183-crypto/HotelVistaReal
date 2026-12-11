using System.Text.Json;

namespace HotelVistaReal.Datos
{
    // Lee la configuración del sistema desde el archivo config.json (uso de archivos JSON)
    public class Configuracion
    {
        public string NombreHotel { get; set; }
        public string CadenaConexion { get; set; }
        public decimal Impuesto { get; set; }

        private static Configuracion actual;

        public static Configuracion Obtener()
        {
            if (actual == null)
            {
                string ruta = Path.Combine(AppContext.BaseDirectory, "config.json");

                if (!File.Exists(ruta))
                {
                    throw new FileNotFoundException("No se encontró el archivo de configuración config.json");
                }

                string json = File.ReadAllText(ruta);
                JsonSerializerOptions opciones = new JsonSerializerOptions();
                opciones.PropertyNameCaseInsensitive = true;
                actual = JsonSerializer.Deserialize<Configuracion>(json, opciones);
            }

            return actual;
        }
    }
}
