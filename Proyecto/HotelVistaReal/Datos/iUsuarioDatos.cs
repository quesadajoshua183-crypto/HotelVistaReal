using HotelVistaReal.Entidades;

namespace HotelVistaReal.Datos
{
    public interface iUsuarioDatos
    {
        void Insertar(Usuario usuario);

        List<Usuario> ObtenerTodos();

        Usuario BuscarPorNombreUsuario(string nombreUsuario);

        void Actualizar(Usuario usuario);

        void CambiarContrasena(int idUsuario, string contrasenaHash);
    }
}
