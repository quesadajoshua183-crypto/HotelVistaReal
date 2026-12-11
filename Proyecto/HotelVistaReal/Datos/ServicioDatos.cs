using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Datos
{
    public class ServicioDatos : iServicioDatos
    {
        // La cadena de conexión se lee de config.json
        string conexion = Configuracion.Obtener().CadenaConexion;

        private const string columnas = "IdServicio, Nombre, Descripcion, Precio";

        public void Insertar(Servicio servicio)
        {
            string sql = "INSERT INTO Servicios (Nombre, Descripcion, Precio) VALUES (@nombre, @descripcion, @precio);";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nombre", servicio.Nombre);
                cmd.Parameters.AddWithValue("@descripcion", (string.IsNullOrWhiteSpace(servicio.Descripcion) ? (object)DBNull.Value : servicio.Descripcion));
                cmd.Parameters.AddWithValue("@precio", servicio.Precio);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Servicio> ObtenerTodos()
        {
            List<Servicio> servicios = new List<Servicio>();
            string sql = "SELECT " + columnas + " FROM Servicios ORDER BY Nombre;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    while (respuestaBD.Read())
                    {
                        servicios.Add(CrearServicio(respuestaBD));
                    }
                }
            }

            return servicios;
        }

        public Servicio BuscarPorId(int idServicio)
        {
            string sql = "SELECT " + columnas + " FROM Servicios WHERE IdServicio = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idServicio);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    if (respuestaBD.Read())
                    {
                        return CrearServicio(respuestaBD);
                    }
                }
            }

            return null;
        }

        public void Actualizar(Servicio servicio)
        {
            string sql = "UPDATE Servicios SET Nombre = @nombre, Descripcion = @descripcion, Precio = @precio WHERE IdServicio = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nombre", servicio.Nombre);
                cmd.Parameters.AddWithValue("@descripcion", (string.IsNullOrWhiteSpace(servicio.Descripcion) ? (object)DBNull.Value : servicio.Descripcion));
                cmd.Parameters.AddWithValue("@precio", servicio.Precio);
                cmd.Parameters.AddWithValue("@id", servicio.IdServicio);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró el servicio que se quiere modificar");
                }
            }
        }

        public void Eliminar(int idServicio)
        {
            string sql = "DELETE FROM Servicios WHERE IdServicio = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idServicio);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró el servicio que se quiere eliminar");
                }
            }
        }

        private Servicio CrearServicio(SqlDataReader respuestaBD)
        {
            Servicio servicio = new Servicio();
            servicio.IdServicio = Convert.ToInt32(respuestaBD["IdServicio"]);
            servicio.Nombre = respuestaBD["Nombre"].ToString();
            servicio.Descripcion = respuestaBD["Descripcion"].ToString();
            servicio.Precio = Convert.ToDecimal(respuestaBD["Precio"]);
            return servicio;
        }
    }
}
