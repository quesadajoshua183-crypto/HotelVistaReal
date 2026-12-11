namespace HotelVistaReal.Entidades
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string NombreUsuario { get; set; }
        public string ContrasenaHash { get; set; }
        public int IdRol { get; set; }
        public string NombreRol { get; set; }
        public bool Activo { get; set; }

        public Usuario()
        {
            Activo = true;
        }

        public Usuario(int idUsuario, string nombre, string nombreUsuario, string contrasenaHash, int idRol, string nombreRol, bool activo)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            NombreUsuario = nombreUsuario;
            ContrasenaHash = contrasenaHash;
            IdRol = idRol;
            NombreRol = nombreRol;
            Activo = activo;
        }
    }
}
