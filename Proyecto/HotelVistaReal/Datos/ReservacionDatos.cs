using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Datos
{
    public class ReservacionDatos : iReservacionDatos
    {
        // La cadena de conexión se lee de config.json
        string conexion = Configuracion.Obtener().CadenaConexion;

        private const string consultaBase = "SELECT r.IdReservacion, r.IdCliente, r.IdHabitacion, r.FechaReservacion, r.FechaEntrada, r.FechaSalida, r.CantidadHuespedes, r.Estado, " +
                                            "c.Nombre + ' ' + c.Apellidos AS NombreCliente, h.NumeroHabitacion " +
                                            "FROM Reservaciones r " +
                                            "INNER JOIN Clientes c ON r.IdCliente = c.IdCliente " +
                                            "INNER JOIN Habitaciones h ON r.IdHabitacion = h.IdHabitacion ";

        public int Insertar(Reservacion reservacion)
        {
            string sql = "INSERT INTO Reservaciones (IdCliente, IdHabitacion, FechaReservacion, FechaEntrada, FechaSalida, CantidadHuespedes, Estado) " +
                         "VALUES (@idCliente, @idHabitacion, @fechaReservacion, @entrada, @salida, @huespedes, @estado); " +
                         "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idCliente", reservacion.IdCliente);
                cmd.Parameters.AddWithValue("@idHabitacion", reservacion.IdHabitacion);
                cmd.Parameters.AddWithValue("@fechaReservacion", DateTime.Now);
                cmd.Parameters.AddWithValue("@entrada", reservacion.FechaEntrada.Date);
                cmd.Parameters.AddWithValue("@salida", reservacion.FechaSalida.Date);
                cmd.Parameters.AddWithValue("@huespedes", reservacion.CantidadHuespedes);
                cmd.Parameters.AddWithValue("@estado", reservacion.Estado);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public List<Reservacion> ObtenerTodas()
        {
            List<Reservacion> reservaciones = new List<Reservacion>();
            string sql = consultaBase + "ORDER BY r.FechaEntrada DESC, r.IdReservacion DESC;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    while (respuestaBD.Read())
                    {
                        reservaciones.Add(CrearReservacion(respuestaBD));
                    }
                }
            }

            return reservaciones;
        }

        public List<Reservacion> ObtenerPorCliente(int idCliente)
        {
            List<Reservacion> reservaciones = new List<Reservacion>();
            string sql = consultaBase + "WHERE r.IdCliente = @idCliente ORDER BY r.FechaEntrada DESC;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idCliente", idCliente);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    while (respuestaBD.Read())
                    {
                        reservaciones.Add(CrearReservacion(respuestaBD));
                    }
                }
            }

            return reservaciones;
        }

        public Reservacion BuscarPorId(int idReservacion)
        {
            string sql = consultaBase + "WHERE r.IdReservacion = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idReservacion);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    if (respuestaBD.Read())
                    {
                        return CrearReservacion(respuestaBD);
                    }
                }
            }

            return null;
        }

        public void Actualizar(Reservacion reservacion)
        {
            string sql = "UPDATE Reservaciones SET IdCliente = @idCliente, IdHabitacion = @idHabitacion, FechaEntrada = @entrada, FechaSalida = @salida, CantidadHuespedes = @huespedes WHERE IdReservacion = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idCliente", reservacion.IdCliente);
                cmd.Parameters.AddWithValue("@idHabitacion", reservacion.IdHabitacion);
                cmd.Parameters.AddWithValue("@entrada", reservacion.FechaEntrada.Date);
                cmd.Parameters.AddWithValue("@salida", reservacion.FechaSalida.Date);
                cmd.Parameters.AddWithValue("@huespedes", reservacion.CantidadHuespedes);
                cmd.Parameters.AddWithValue("@id", reservacion.IdReservacion);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró la reservación que se quiere modificar");
                }
            }
        }

        public void ActualizarEstado(int idReservacion, string estado)
        {
            string sql = "UPDATE Reservaciones SET Estado = @estado WHERE IdReservacion = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@estado", estado);
                cmd.Parameters.AddWithValue("@id", idReservacion);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró la reservación");
                }
            }
        }

        public bool ExisteConflicto(int idHabitacion, DateTime entrada, DateTime salida, int idReservacionExcluir)
        {
            string sql = "SELECT COUNT(*) FROM Reservaciones " +
                         "WHERE IdHabitacion = @idHabitacion AND Estado = 'Activa' AND IdReservacion <> @excluir " +
                         "AND FechaEntrada < @salida AND FechaSalida > @entrada;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idHabitacion", idHabitacion);
                cmd.Parameters.AddWithValue("@excluir", idReservacionExcluir);
                cmd.Parameters.AddWithValue("@entrada", entrada.Date);
                cmd.Parameters.AddWithValue("@salida", salida.Date);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                return cantidad > 0;
            }
        }

        private Reservacion CrearReservacion(SqlDataReader respuestaBD)
        {
            Reservacion reservacion = new Reservacion();
            reservacion.IdReservacion = Convert.ToInt32(respuestaBD["IdReservacion"]);
            reservacion.IdCliente = Convert.ToInt32(respuestaBD["IdCliente"]);
            reservacion.IdHabitacion = Convert.ToInt32(respuestaBD["IdHabitacion"]);
            reservacion.FechaReservacion = Convert.ToDateTime(respuestaBD["FechaReservacion"]);
            reservacion.FechaEntrada = Convert.ToDateTime(respuestaBD["FechaEntrada"]);
            reservacion.FechaSalida = Convert.ToDateTime(respuestaBD["FechaSalida"]);
            reservacion.CantidadHuespedes = Convert.ToInt32(respuestaBD["CantidadHuespedes"]);
            reservacion.Estado = respuestaBD["Estado"].ToString();
            reservacion.NombreCliente = respuestaBD["NombreCliente"].ToString();
            reservacion.NumeroHabitacion = Convert.ToInt32(respuestaBD["NumeroHabitacion"]);
            return reservacion;
        }
    }
}
