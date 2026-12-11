using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Datos
{
    public class DetalleServicioDatos : iDetalleServicioDatos
    {
        // La cadena de conexión se lee de config.json
        string conexion = Configuracion.Obtener().CadenaConexion;

        public void Insertar(DetalleServicio detalle)
        {
            string sql = "INSERT INTO DetalleServicios (IdHospedaje, IdServicio, Cantidad, Subtotal) VALUES (@idHospedaje, @idServicio, @cantidad, @subtotal);";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idHospedaje", detalle.IdHospedaje);
                cmd.Parameters.AddWithValue("@idServicio", detalle.IdServicio);
                cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                cmd.Parameters.AddWithValue("@subtotal", detalle.Subtotal);
                cmd.ExecuteNonQuery();
            }
        }

        public List<DetalleServicio> ObtenerPorHospedaje(int idHospedaje)
        {
            List<DetalleServicio> detalles = new List<DetalleServicio>();
            string sql = "SELECT d.IdDetalleServicio, d.IdHospedaje, d.IdServicio, d.Cantidad, d.Subtotal, s.Nombre AS NombreServicio " +
                         "FROM DetalleServicios d INNER JOIN Servicios s ON d.IdServicio = s.IdServicio " +
                         "WHERE d.IdHospedaje = @idHospedaje ORDER BY d.IdDetalleServicio;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idHospedaje", idHospedaje);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    while (respuestaBD.Read())
                    {
                        DetalleServicio detalle = new DetalleServicio();
                        detalle.IdDetalleServicio = Convert.ToInt32(respuestaBD["IdDetalleServicio"]);
                        detalle.IdHospedaje = Convert.ToInt32(respuestaBD["IdHospedaje"]);
                        detalle.IdServicio = Convert.ToInt32(respuestaBD["IdServicio"]);
                        detalle.Cantidad = Convert.ToInt32(respuestaBD["Cantidad"]);
                        detalle.Subtotal = Convert.ToDecimal(respuestaBD["Subtotal"]);
                        detalle.NombreServicio = respuestaBD["NombreServicio"].ToString();
                        detalles.Add(detalle);
                    }
                }
            }

            return detalles;
        }

        public decimal ObtenerTotalPorHospedaje(int idHospedaje)
        {
            string sql = "SELECT ISNULL(SUM(Subtotal), 0) FROM DetalleServicios WHERE IdHospedaje = @idHospedaje;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idHospedaje", idHospedaje);
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public void Eliminar(int idDetalleServicio)
        {
            string sql = "DELETE FROM DetalleServicios WHERE IdDetalleServicio = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idDetalleServicio);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró el cargo que se quiere eliminar");
                }
            }
        }
    }
}
