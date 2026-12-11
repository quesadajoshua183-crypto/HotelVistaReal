namespace HotelVistaReal.Entidades
{
    public class Servicio
    {
        public int IdServicio { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }

        public Servicio()
        {
        }

        public Servicio(int idServicio, string nombre, string descripcion, decimal precio)
        {
            IdServicio = idServicio;
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
        }

        public override string ToString()
        {
            return Nombre + " (" + Precio.ToString("N0") + ")";
        }
    }
}
