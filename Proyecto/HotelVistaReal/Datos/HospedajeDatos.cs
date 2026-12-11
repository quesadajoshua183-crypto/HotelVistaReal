using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Datos
{
    public class HospedajeDatos : iHospedajeDatos
    {
        // La cadena de conexión se lee de config.json
        string conexion = Configuracion.Obtener().CadenaConexion;

        private const string consultaBase = "SELECT hp.IdHospedaje, hp.IdReservacion, hp.FechaCheckIn, hp.FechaCheckOut, hp.Estado, " +
                                            "c.Nombre + ' ' + c.Apellidos AS NombreCliente, hab.IdHabitacion, hab.NumeroHabitacion, hab.Tarifa " +
                                            "FROM Hospedajes hp " +
                                            "INNER JOIN Reservaciones r ON hp.IdReservacion = r.IdReservacion " +
                                            "INNER JOIN Clientes c ON r.IdCliente = c.IdCliente " +
                                            "INNER JOIN Habitaciones hab ON r.IdHabitacion = hab.IdHabitacion ";

        public int Insertar(Hospedaje hospedaje)
        {
            string sql = "INSERT INTO Hospedajes (IdReservacion, FechaCheckIn, FechaCheckOut, Estado) VALUES (@idReservacion, @checkIn, NULL, @estado); " +
                         "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idReservacion", hospedaje.IdReservacion);
                cmd.Parameters.AddWithValue("@checkIn", hospedaje.FechaCheckIn);
                cmd.Parameters.AddWithValue("@estado", hospedaje.Estado);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void RegistrarCheckOut(int idHospedaje, DateTime fechaCheckOut)
        {
            string sql = "UPDATE Hospedajes SET FechaCheckOut = @checkOut, Estado = 'Finalizado' WHERE IdHospedaje = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@checkOut", fechaCheckOut);
                cmd.Parameters.AddWithValue("@id", idHospedaje);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró el hospedaje");
                }
            }
        }

        public int CheckInConTransaccion(int idReservacion, int idHabitacion, DateTime fechaCheckIn)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string sqlHospedaje = "INSERT INTO Hospedajes (IdReservacion, FechaCheckIn, FechaCheckOut, Estado) VALUES (@idReservacion, @checkIn, NULL, 'Activo'); " +
                                          "SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    SqlCommand cmdHospedaje = new SqlCommand(sqlHospedaje, con, transaccion);
                    cmdHospedaje.Parameters.AddWithValue("@idReservacion", idReservacion);
                    cmdHospedaje.Parameters.AddWithValue("@checkIn", fechaCheckIn);
                    int idHospedaje = Convert.ToInt32(cmdHospedaje.ExecuteScalar());

                    string sqlHabitacion = "UPDATE Habitaciones SET Estado = 'Ocupada' WHERE IdHabitacion = @idHabitacion;";
                    SqlCommand cmdHabitacion = new SqlCommand(sqlHabitacion, con, transaccion);
                    cmdHabitacion.Parameters.AddWithValue("@idHabitacion", idHabitacion);
                    cmdHabitacion.ExecuteNonQuery();

                    transaccion.Commit();
                    return idHospedaje;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        public void AnularCheckInConTransaccion(int idHospedaje, int idHabitacion)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    SqlCommand cmdServicios = new SqlCommand("DELETE FROM DetalleServicios WHERE IdHospedaje = @id;", con, transaccion);
                    cmdServicios.Parameters.AddWithValue("@id", idHospedaje);
                    cmdServicios.ExecuteNonQuery();

                    SqlCommand cmdHospedaje = new SqlCommand("DELETE FROM Hospedajes WHERE IdHospedaje = @id AND Estado = 'Activo';", con, transaccion);
                    cmdHospedaje.Parameters.AddWithValue("@id", idHospedaje);

                    if (cmdHospedaje.ExecuteNonQuery() == 0)
                    {
                        throw new Exception("El hospedaje no existe o ya fue finalizado");
                    }

                    SqlCommand cmdHabitacion = new SqlCommand("UPDATE Habitaciones SET Estado = 'Reservada' WHERE IdHabitacion = @idHabitacion;", con, transaccion);
                    cmdHabitacion.Parameters.AddWithValue("@idHabitacion", idHabitacion);
                    cmdHabitacion.ExecuteNonQuery();

                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        public void CheckOutConTransaccion(int idHospedaje, int idReservacion, int idHabitacion, DateTime fechaCheckOut)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string sqlHospedaje = "UPDATE Hospedajes SET FechaCheckOut = @checkOut, Estado = 'Finalizado' WHERE IdHospedaje = @id AND Estado = 'Activo';";
                    SqlCommand cmdHospedaje = new SqlCommand(sqlHospedaje, con, transaccion);
                    cmdHospedaje.Parameters.AddWithValue("@checkOut", fechaCheckOut);
                    cmdHospedaje.Parameters.AddWithValue("@id", idHospedaje);

                    if (cmdHospedaje.ExecuteNonQuery() == 0)
                    {
                        throw new Exception("El hospedaje no existe o ya fue finalizado");
                    }

                    string sqlReservacion = "UPDATE Reservaciones SET Estado = 'Completada' WHERE IdReservacion = @idReservacion;";
                    SqlCommand cmdReservacion = new SqlCommand(sqlReservacion, con, transaccion);
                    cmdReservacion.Parameters.AddWithValue("@idReservacion", idReservacion);
                    cmdReservacion.ExecuteNonQuery();

                    string sqlHabitacion = "UPDATE Habitaciones SET Estado = 'Limpieza' WHERE IdHabitacion = @idHabitacion;";
                    SqlCommand cmdHabitacion = new SqlCommand(sqlHabitacion, con, transaccion);
                    cmdHabitacion.Parameters.AddWithValue("@idHabitacion", idHabitacion);
                    cmdHabitacion.ExecuteNonQuery();

                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        public List<Hospedaje> ObtenerTodos()
        {
            return Consultar(consultaBase + "ORDER BY hp.FechaCheckIn DESC;", null);
        }

        public List<Hospedaje> ObtenerActivos()
        {
            return Consultar(consultaBase + "WHERE hp.Estado = 'Activo' ORDER BY hp.FechaCheckIn DESC;", null);
        }

        public Hospedaje BuscarPorId(int idHospedaje)
        {
            List<Hospedaje> lista = Consultar(consultaBase + "WHERE hp.IdHospedaje = @id;", idHospedaje);

            if (lista.Count > 0)
            {
                return lista[0];
            }

            return null;
        }

        public Hospedaje BuscarPorReservacion(int idReservacion)
        {
            List<Hospedaje> lista = Consultar(consultaBase + "WHERE hp.IdReservacion = @id;", idReservacion);

            if (lista.Count > 0)
            {
                return lista[0];
            }

            return null;
        }

        // Ejecuta la consulta; si recibe un parámetro lo envía como @id
        private List<Hospedaje> Consultar(string sql, int? parametroId)
        {
            List<Hospedaje> hospedajes = new List<Hospedaje>();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);

                if (parametroId.HasValue)
                {
                    cmd.Parameters.AddWithValue("@id", parametroId.Value);
                }

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    while (respuestaBD.Read())
                    {
                        hospedajes.Add(CrearHospedaje(respuestaBD));
                    }
                }
            }

            return hospedajes;
        }

        private Hospedaje CrearHospedaje(SqlDataReader respuestaBD)
        {
            Hospedaje hospedaje = new Hospedaje();
            hospedaje.IdHospedaje = Convert.ToInt32(respuestaBD["IdHospedaje"]);
            hospedaje.IdReservacion = Convert.ToInt32(respuestaBD["IdReservacion"]);
            hospedaje.FechaCheckIn = Convert.ToDateTime(respuestaBD["FechaCheckIn"]);
            hospedaje.FechaCheckOut = (respuestaBD["FechaCheckOut"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(respuestaBD["FechaCheckOut"]));
            hospedaje.Estado = respuestaBD["Estado"].ToString();
            hospedaje.NombreCliente = respuestaBD["NombreCliente"].ToString();
            hospedaje.IdHabitacion = Convert.ToInt32(respuestaBD["IdHabitacion"]);
            hospedaje.NumeroHabitacion = Convert.ToInt32(respuestaBD["NumeroHabitacion"]);
            hospedaje.Tarifa = Convert.ToDecimal(respuestaBD["Tarifa"]);
            return hospedaje;
        }
    }
}
