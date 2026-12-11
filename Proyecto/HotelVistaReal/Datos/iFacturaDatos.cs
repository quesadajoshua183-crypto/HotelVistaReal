using HotelVistaReal.Entidades;

namespace HotelVistaReal.Datos
{
    public interface iFacturaDatos
    {
        // Devuelve el Id de la factura creada
        int Insertar(Factura factura);

        List<Factura> ObtenerTodas();

        Factura BuscarPorId(int idFactura);

        Factura BuscarPorHospedaje(int idHospedaje);
    }
}
