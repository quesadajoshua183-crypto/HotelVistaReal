using HotelVistaReal.Entidades;

namespace HotelVistaReal.Datos
{
    public interface iServicioDatos
    {
        void Insertar(Servicio servicio);

        List<Servicio> ObtenerTodos();

        Servicio BuscarPorId(int idServicio);

        void Actualizar(Servicio servicio);

        void Eliminar(int idServicio);
    }
}
