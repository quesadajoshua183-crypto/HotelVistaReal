using HotelVistaReal.Entidades;

namespace HotelVistaReal.Datos
{
    public interface iClienteDatos
    {
        void Insertar(Cliente cliente);

        List<Cliente> ObtenerTodos();

        Cliente BuscarPorId(int idCliente);

        Cliente BuscarPorIdentificacion(string identificacion);

        void Actualizar(Cliente cliente);

        void Eliminar(int idCliente);
    }
}
