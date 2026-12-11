using HotelVistaReal.Entidades;

namespace HotelVistaReal.Datos
{
    public interface iDetalleServicioDatos
    {
        void Insertar(DetalleServicio detalle);

        List<DetalleServicio> ObtenerPorHospedaje(int idHospedaje);

        // Suma de los subtotales de los servicios usados en un hospedaje
        decimal ObtenerTotalPorHospedaje(int idHospedaje);

        void Eliminar(int idDetalleServicio);
    }
}
