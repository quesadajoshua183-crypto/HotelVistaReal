using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;

namespace HotelVistaReal.Negocio
{
    public class UsuarioNegocio
    {
        private iUsuarioDatos datos;

        public UsuarioNegocio(iUsuarioDatos datos)
        {
            this.datos = datos;
        }

        // Valida las credenciales y, si son correctas, guarda el usuario en la sesión
        public Usuario IniciarSesion(string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                throw new Exception("Debe escribir el usuario y la contraseña");
            }

            Usuario usuario = datos.BuscarPorNombreUsuario(nombreUsuario.Trim());

            if (usuario == null || usuario.ContrasenaHash != Seguridad.CalcularHash(contrasena))
            {
                throw new Exception("Usuario o contraseña incorrectos");
            }

            if (!usuario.Activo)
            {
                throw new Exception("El usuario está desactivado. Consulte con el administrador");
            }

            Sesion.UsuarioActual = usuario;
            return usuario;
        }
    }
}
