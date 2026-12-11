namespace HotelVistaReal.Entidades
{
    // Reúne todos los datos que se muestran o se imprimen de una factura
    public class ResumenFactura
    {
        public Factura Factura { get; set; }
        public string NombreCliente { get; set; }
        public int NumeroHabitacion { get; set; }
        public DateTime FechaCheckIn { get; set; }
        public DateTime? FechaCheckOut { get; set; }
        public int Noches { get; set; }
        public decimal TarifaNoche { get; set; }
        public decimal CargoHabitacion { get; set; }
        public List<DetalleServicio> Servicios { get; set; }
        public decimal TotalServicios { get; set; }

        public ResumenFactura()
        {
            Servicios = new List<DetalleServicio>();
        }
    }
}
