namespace HotelVistaReal.Entidades
{
    public class Factura
    {
        public int IdFactura { get; set; }
        public int IdHospedaje { get; set; }
        public DateTime FechaFactura { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }

        // Datos que se llenan al consultar con JOIN (solo para mostrar)
        public string NombreCliente { get; set; }
        public int NumeroHabitacion { get; set; }

        public Factura()
        {
            FechaFactura = DateTime.Now;
        }

        // Impuesto = (Subtotal - Descuento) * porcentaje     Total = Subtotal - Descuento + Impuesto
        public void CalcularTotales(decimal subtotal, decimal descuento, decimal porcentajeImpuesto)
        {
            Subtotal = subtotal;
            Descuento = descuento;
            Impuesto = Math.Round((subtotal - descuento) * porcentajeImpuesto, 2);
            Total = subtotal - descuento + Impuesto;
        }
    }
}
