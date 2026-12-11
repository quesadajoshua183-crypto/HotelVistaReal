namespace HotelVistaReal.Entidades
{
    public class Reservacion
    {
        public int IdReservacion { get; set; }
        public int IdCliente { get; set; }
        public int IdHabitacion { get; set; }
        public DateTime FechaReservacion { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int CantidadHuespedes { get; set; }
        public string Estado { get; set; }

        // Datos que se llenan al consultar con JOIN (solo para mostrar)
        public string NombreCliente { get; set; }
        public int NumeroHabitacion { get; set; }

        public Reservacion()
        {
            Estado = "Activa";
            CantidadHuespedes = 1;
        }

        public int Noches
        {
            get { return (FechaSalida.Date - FechaEntrada.Date).Days; }
        }

        public override string ToString()
        {
            return "#" + IdReservacion + " - " + NombreCliente + " - Hab. " + NumeroHabitacion + " - " + FechaEntrada.ToString("dd/MM") + " al " + FechaSalida.ToString("dd/MM/yyyy");
        }
    }
}
