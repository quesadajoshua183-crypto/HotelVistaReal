using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Datos
{
    public class UsuarioDatos : iUsuarioDatos
    {
        // La cadena de conexión se lee de config.json
        string conexion = Configuracion.Obtener().CadenaConexion;

        private const string consultaBase = "SELECT u.IdUsuario, u.Nombre, u.NombreUsuario, u.ContrasenaHash, u.IdRol, r.NombreRol, u.Activo " +
                                            "FROM Usuarios u INNER JOIN Roles r ON u.IdRol = r.IdRol ";

        public void Insertar(Usuario usuario)
        {
            string sql = "INSERT INTO Usuarios (Nombre, NombreUsuario, ContrasenaHash, IdRol, Activo) VALUES (@nombre, @usuario, @hash, @idRol, @activo);";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@usuario", usuario.NombreUsuario);
                cmd.Parameters.AddWithValue("@hash", usuario.ContrasenaHash);
                cmd.Parameters.AddWithValue("@idRol", usuario.IdRol);
                cmd.Parameters.AddWithValue("@activo", usuario.Activo);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> ObtenerTodos()
        {
            List<Usuario> usuarios = new List<Usuario>();
            string sql = consultaBase + "ORDER BY u.NombreUsuario;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    while (respuestaBD.Read())
                    {
                        usuarios.Add(CrearUsuario(respuestaBD));
                    }
                }
            }

            return usuarios;
        }

        public Usuario BuscarPorNombreUsuario(string nombreUsuario)
        {
            string sql = consultaBase + "WHERE u.NombreUsuario = @usuario;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    if (respuestaBD.Read())
                    {
                        return CrearUsuario(respuestaBD);
                    }
                }
            }

            return null;
        }

        public void Actualizar(Usuario usuario)
        {
            string sql = "UPDATE Usuarios SET Nombre = @nombre, NombreUsuario = @usuario, IdRol = @idRol, Activo = @activo WHERE IdUsuario = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@usuario", usuario.NombreUsuario);
                cmd.Parameters.AddWithValue("@idRol", usuario.IdRol);
                cmd.Parameters.AddWithValue("@activo", usuario.Activo);
                cmd.Parameters.AddWithValue("@id", usuario.IdUsuario);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró el usuario que se quiere modificar");
                }
            }
        }

        public void CambiarContrasena(int idUsuario, string contrasenaHash)
        {
            string sql = "UPDATE Usuarios SET ContrasenaHash = @hash WHERE IdUsuario = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@hash", contrasenaHash);
                cmd.Parameters.AddWithValue("@id", idUsuario);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró el usuario al que se le quiere cambiar la contraseña");
                }
            }
        }

        private Usuario CrearUsuario(SqlDataReader respuestaBD)
        {
            Usuario usuario = new Usuario();
            usuario.IdUsuario = Convert.ToInt32(respuestaBD["IdUsuario"]);
            usuario.Nombre = respuestaBD["Nombre"].ToString();
            usuario.NombreUsuario = respuestaBD["NombreUsuario"].ToString();
            usuario.ContrasenaHash = respuestaBD["ContrasenaHash"].ToString();
            usuario.IdRol = Convert.ToInt32(respuestaBD["IdRol"]);
            usuario.NombreRol = respuestaBD["NombreRol"].ToString();
            usuario.Activo = Convert.ToBoolean(respuestaBD["Activo"]);
            return usuario;
        }
    }
}
