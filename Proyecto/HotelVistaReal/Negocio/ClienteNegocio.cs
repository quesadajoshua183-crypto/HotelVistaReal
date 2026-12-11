using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;
using Microsoft.Data.SqlClient;

namespace HotelVistaReal.Negocio
{
    public class ClienteNegocio
    {
        private iClienteDatos datos;

        public ClienteNegocio(iClienteDatos datos)
        {
            this.datos = datos;
        }

        public void Registrar(Cliente cliente)
        {
            Validar(cliente);

            if (datos.BuscarPorIdentificacion(cliente.Identificacion) != null)
            {
                throw new Exception("Ya existe un cliente con esa identificación");
            }

            datos.Insertar(cliente);
        }

        public void Modificar(Cliente cliente)
        {
            Validar(cliente);

            Cliente otro = datos.BuscarPorIdentificacion(cliente.Identificacion);

            if (otro != null && otro.IdCliente != cliente.IdCliente)
            {
                throw new Exception("Ya existe otro cliente con esa identificación");
            }

            datos.Actualizar(cliente);
        }

        public void Eliminar(int idCliente)
        {
            try
            {
                datos.Eliminar(idCliente);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                // 547 = el cliente está relacionado con reservaciones
                throw new Exception("No se puede eliminar el cliente porque tiene reservaciones registradas");
            }
        }

        public List<Cliente> Listar()
        {
            return datos.ObtenerTodos();
        }

        // Búsqueda con LINQ por identificación, nombre o apellidos
        public List<Cliente> Filtrar(List<Cliente> lista, string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return lista;
            }

            string buscado = texto.Trim().ToLower();

            return lista.Where(c => c.Identificacion.ToLower().Contains(buscado)
                                 || c.Nombre.ToLower().Contains(buscado)
                                 || c.Apellidos.ToLower().Contains(buscado)).ToList();
        }

        private void Validar(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Identificacion))
            {
                throw new Exception("La identificación es obligatoria");
            }

            if (!cliente.Identificacion.All(char.IsDigit) || cliente.Identificacion.Length < 9 || cliente.Identificacion.Length > 12)
            {
                throw new Exception("La identificación debe tener entre 9 y 12 números");
            }

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                throw new Exception("El nombre es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(cliente.Apellidos))
            {
                throw new Exception("Los apellidos son obligatorios");
            }

            if (!string.IsNullOrWhiteSpace(cliente.Telefono) && (!cliente.Telefono.All(char.IsDigit) || cliente.Telefono.Length != 8))
            {
                throw new Exception("El teléfono debe tener 8 números");
            }

            if (!string.IsNullOrWhiteSpace(cliente.Correo) && (!cliente.Correo.Contains("@") || !cliente.Correo.Contains(".")))
            {
                throw new Exception("El correo no tiene un formato válido");
            }
        }
    }
}
