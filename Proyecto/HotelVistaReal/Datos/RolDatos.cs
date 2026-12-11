using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Datos
{
    public class RolDatos : iRolDatos
    {
        // La cadena de conexión se lee de config.json
        string conexion = Configuracion.Obtener().CadenaConexion;

        public List<Rol> ObtenerTodos()
        {
            List<Rol> roles = new List<Rol>();
            string sql = "SELECT IdRol, NombreRol, Descripcion FROM Roles ORDER BY IdRol;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    while (respuestaBD.Read())
                    {
                        Rol rol = new Rol();
                        rol.IdRol = Convert.ToInt32(respuestaBD["IdRol"]);
                        rol.NombreRol = respuestaBD["NombreRol"].ToString();
                        rol.Descripcion = respuestaBD["Descripcion"].ToString();
                        roles.Add(rol);
                    }
                }
            }

            return roles;
        }
    }
}
