namespace HotelVistaReal.Entidades
{
    public class DetalleServicio
    {
        public int IdDetalleServicio { get; set; }
        public int IdHospedaje { get; set; }
        public int IdServicio { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }

        // Dato que se llena al consultar con JOIN (solo para mostrar)
        public string NombreServicio { get; set; }
    }
}
