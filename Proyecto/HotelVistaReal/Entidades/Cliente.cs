namespace HotelVistaReal.Entidades
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }

        public Cliente()
        {
        }

        public Cliente(int idCliente, string identificacion, string nombre, string apellidos, string telefono, string correo, string direccion)
        {
            IdCliente = idCliente;
            Identificacion = identificacion;
            Nombre = nombre;
            Apellidos = apellidos;
            Telefono = telefono;
            Correo = correo;
            Direccion = direccion;
        }

        public string NombreCompleto
        {
            get { return Nombre + " " + Apellidos; }
        }

        public override string ToString()
        {
            return NombreCompleto + " (" + Identificacion + ")";
        }
    }
}
