using HotelVistaReal.Entidades;

namespace HotelVistaReal.Negocio
{
    // Guarda el usuario que inició sesión y decide a qué módulos puede entrar según su rol
    public static class Sesion
    {
        public static Usuario UsuarioActual { get; set; }

        // Roles que pueden ver cada módulo
        private static Dictionary<string, List<string>> permisosVer = new Dictionary<string, List<string>>
        {
            { "Clientes", new List<string> { "Administrador", "Recepcionista", "Facturacion" } },
            { "Habitaciones", new List<string> { "Administrador", "Recepcionista", "Gerente" } },
            { "Reservaciones", new List<string> { "Administrador", "Recepcionista" } },
            { "Hospedaje", new List<string> { "Administrador", "Recepcionista" } },
            { "Facturacion", new List<string> { "Administrador", "Facturacion" } },
            { "Reportes", new List<string> { "Administrador", "Facturacion", "Gerente" } },
            { "Dashboard", new List<string> { "Administrador", "Gerente" } }
        };

        // Roles que pueden agregar, modificar y eliminar en cada módulo
        private static Dictionary<string, List<string>> permisosEditar = new Dictionary<string, List<string>>
        {
            { "Clientes", new List<string> { "Administrador", "Recepcionista" } },
            { "Habitaciones", new List<string> { "Administrador" } },
            { "EstadoHabitacion", new List<string> { "Administrador", "Recepcionista" } },
            { "Reservaciones", new List<string> { "Administrador", "Recepcionista" } },
            { "Hospedaje", new List<string> { "Administrador", "Recepcionista" } },
            { "Facturacion", new List<string> { "Administrador", "Facturacion" } }
        };

        public static bool PuedeVer(string modulo)
        {
            if (UsuarioActual == null || !permisosVer.ContainsKey(modulo))
            {
                return false;
            }

            return permisosVer[modulo].Contains(UsuarioActual.NombreRol);
        }

        public static bool PuedeEditar(string modulo)
        {
            if (UsuarioActual == null || !permisosEditar.ContainsKey(modulo))
            {
                return false;
            }

            return permisosEditar[modulo].Contains(UsuarioActual.NombreRol);
        }

        public static void CerrarSesion()
        {
            UsuarioActual = null;
        }
    }
}
