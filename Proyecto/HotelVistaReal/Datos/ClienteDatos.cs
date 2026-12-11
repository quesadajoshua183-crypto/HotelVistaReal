using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Datos
{
    public class ClienteDatos : iClienteDatos
    {
        // La cadena de conexión se lee de config.json
        string conexion = Configuracion.Obtener().CadenaConexion;

        private const string columnas = "IdCliente, Identificacion, Nombre, Apellidos, Telefono, Correo, Direccion";

        public void Insertar(Cliente cliente)
        {
            string sql = "INSERT INTO Clientes (Identificacion, Nombre, Apellidos, Telefono, Correo, Direccion) VALUES (@identificacion, @nombre, @apellidos, @telefono, @correo, @direccion);";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@identificacion", cliente.Identificacion);
                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@apellidos", cliente.Apellidos);
                cmd.Parameters.AddWithValue("@telefono", (string.IsNullOrWhiteSpace(cliente.Telefono) ? (object)DBNull.Value : cliente.Telefono));
                cmd.Parameters.AddWithValue("@correo", (string.IsNullOrWhiteSpace(cliente.Correo) ? (object)DBNull.Value : cliente.Correo));
                cmd.Parameters.AddWithValue("@direccion", (string.IsNullOrWhiteSpace(cliente.Direccion) ? (object)DBNull.Value : cliente.Direccion));
                cmd.ExecuteNonQuery();
            }
        }

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> clientes = new List<Cliente>();
            string sql = "SELECT " + columnas + " FROM Clientes ORDER BY Apellidos, Nombre;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    while (respuestaBD.Read())
                    {
                        clientes.Add(CrearCliente(respuestaBD));
                    }
                }
            }

            return clientes;
        }

        public Cliente BuscarPorId(int idCliente)
        {
            string sql = "SELECT " + columnas + " FROM Clientes WHERE IdCliente = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCliente);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    if (respuestaBD.Read())
                    {
                        return CrearCliente(respuestaBD);
                    }
                }
            }

            return null;
        }

        public Cliente BuscarPorIdentificacion(string identificacion)
        {
            string sql = "SELECT " + columnas + " FROM Clientes WHERE Identificacion = @identificacion;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@identificacion", identificacion);

                using (SqlDataReader respuestaBD = cmd.ExecuteReader())
                {
                    if (respuestaBD.Read())
                    {
                        return CrearCliente(respuestaBD);
                    }
                }
            }

            return null;
        }

        public void Actualizar(Cliente cliente)
        {
            string sql = "UPDATE Clientes SET Identificacion = @identificacion, Nombre = @nombre, Apellidos = @apellidos, Telefono = @telefono, Correo = @correo, Direccion = @direccion WHERE IdCliente = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@identificacion", cliente.Identificacion);
                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@apellidos", cliente.Apellidos);
                cmd.Parameters.AddWithValue("@telefono", (string.IsNullOrWhiteSpace(cliente.Telefono) ? (object)DBNull.Value : cliente.Telefono));
                cmd.Parameters.AddWithValue("@correo", (string.IsNullOrWhiteSpace(cliente.Correo) ? (object)DBNull.Value : cliente.Correo));
                cmd.Parameters.AddWithValue("@direccion", (string.IsNullOrWhiteSpace(cliente.Direccion) ? (object)DBNull.Value : cliente.Direccion));
                cmd.Parameters.AddWithValue("@id", cliente.IdCliente);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró el cliente que se quiere modificar");
                }
            }
        }

        public void Eliminar(int idCliente)
        {
            string sql = "DELETE FROM Clientes WHERE IdCliente = @id;";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCliente);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas == 0)
                {
                    throw new Exception("No se encontró el cliente que se quiere eliminar");
                }
            }
        }

        private Cliente CrearCliente(SqlDataReader respuestaBD)
        {
            Cliente cliente = new Cliente();
            cliente.IdCliente = Convert.ToInt32(respuestaBD["IdCliente"]);
            cliente.Identificacion = respuestaBD["Identificacion"].ToString();
            cliente.Nombre = respuestaBD["Nombre"].ToString();
            cliente.Apellidos = respuestaBD["Apellidos"].ToString();
            cliente.Telefono = respuestaBD["Telefono"].ToString();
            cliente.Correo = respuestaBD["Correo"].ToString();
            cliente.Direccion = respuestaBD["Direccion"].ToString();
            return cliente;
        }
    }
}
