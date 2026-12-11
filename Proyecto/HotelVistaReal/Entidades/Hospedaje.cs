namespace HotelVistaReal.Entidades
{
    public class Hospedaje
    {
        public int IdHospedaje { get; set; }
        public int IdReservacion { get; set; }
        public DateTime FechaCheckIn { get; set; }
        public DateTime? FechaCheckOut { get; set; }
        public string Estado { get; set; }

        // Datos que se llenan al consultar con JOIN (solo para mostrar y facturar)
        public string NombreCliente { get; set; }
        public int IdHabitacion { get; set; }
        public int NumeroHabitacion { get; set; }
        public decimal Tarifa { get; set; }

        public Hospedaje()
        {
            Estado = "Activo";
        }

        public override string ToString()
        {
            string salida = FechaCheckOut.HasValue ? FechaCheckOut.Value.ToString("dd/MM/yyyy") : "-";
            return "#" + IdHospedaje + " - " + NombreCliente + " - Hab. " + NumeroHabitacion + " - salida " + salida;
        }
    }
}
