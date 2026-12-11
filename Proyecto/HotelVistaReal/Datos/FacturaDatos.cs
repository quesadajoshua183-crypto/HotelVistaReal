using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Datos
{
    public class FacturaDatos : iFacturaDatos
    {
        // La cadena de conexión se lee de config.json
        string conexion = Configuracion.Obtener().CadenaConexion;

        private const string consultaBase = "SELECT f.IdFactura, f.IdHospedaje, f.FechaFactura, f.Subtotal, f.Impuesto, f.Descuento, f.Total, " +
                                            "c.Nombre + ' ' + c.Apellidos AS NombreCliente, hab.NumeroHabitacion " +
                                            "FROM Facturas f " +
                                            "INNER JOIN Hospedajes hp ON f.IdHospedaje = hp.IdHospedaje " +
                                            "INNER JOIN Reservaciones r ON hp.IdReservacion = r.IdReservacion " +
                                            "INNER JOIN Clientes c ON r.IdCliente = c.IdCliente " +
                                            "INNER JOIN Habitaciones hab ON r.IdHabitacion = hab.IdHabitacion ";

        public int Insertar(Factura factura)
        {
            string sql = "INSERT INTO Facturas (IdHospedaje, FechaFactura, Subtotal, Impuesto, Descuento, Total) " +
                         "VALUES (@idHospedaje, @fecha, @subtotal, @impuesto, @descuento, @total); " +
                         "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idHospedaje", factura.IdHospedaje);
                cmd.Parameters.AddWithValue("@fecha", factura.FechaFactura);
                cmd.Parameters.AddWithValue("@subtotal", factura.Subtotal);
                cmd.Parameters.AddWithValue("@impuesto", factura.Impuesto);
                cmd.Parameters.AddWithValue("@descuento", factura.Descuento);
                cmd.Parameters.AddWithValue("@total", factura.Total);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public List<Factura> ObtenerTodas()
        {
            return Consultar(consultaBase + "ORDER BY f.FechaFactura DESC;", null);
        }

        public Factura BuscarPorId(int idFactura)
        {
            List<Factura> lista = Consultar(consultaBase + "WHERE f.IdFactura = @id;", idFactura);

            if (lista.Count > 0)
            {
                return lista[0];
            }

            return null;
        }

        public Factura BuscarPorHospedaje(int idHospedaje)
        {
            List<Factura> lista = Consultar(consultaBase + "WHERE f.IdHospedaje = @id;", idHospedaje);

            if (lista.Count > 0)
            {
                return lista[0];
            }

            return null;
        }

        // Ejecuta la consulta; si recibe un parámetro lo envía como @id
        private List<Factura> Consultar(string sql, int? parametroId)
        {
            List<Factura> facturas = new List<Factura>();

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
                        Factura factura = new Factura();
                        factura.IdFactura = Convert.ToInt32(respuestaBD["IdFactura"]);
                        factura.IdHospedaje = Convert.ToInt32(respuestaBD["IdHospedaje"]);
                        factura.FechaFactura = Convert.ToDateTime(respuestaBD["FechaFactura"]);
                        factura.Subtotal = Convert.ToDecimal(respuestaBD["Subtotal"]);
                        factura.Impuesto = Convert.ToDecimal(respuestaBD["Impuesto"]);
                        factura.Descuento = Convert.ToDecimal(respuestaBD["Descuento"]);
                        factura.Total = Convert.ToDecimal(respuestaBD["Total"]);
                        factura.NombreCliente = respuestaBD["NombreCliente"].ToString();
                        factura.NumeroHabitacion = Convert.ToInt32(respuestaBD["NumeroHabitacion"]);
                        facturas.Add(factura);
                    }
                }
            }

            return facturas;
        }
    }
}
