namespace HotelVistaReal.Entidades
{
    // Clase abstracta: las habitaciones concretas heredan de ella (herencia y polimorfismo)
    public abstract class Habitacion
    {
        public int IdHabitacion { get; set; }
        public int NumeroHabitacion { get; set; }
        public string Tipo { get; set; }
        public int Capacidad { get; set; }
        public decimal Tarifa { get; set; }
        public string Estado { get; set; }

        public Habitacion(int idHabitacion, int numeroHabitacion, string tipo, int capacidad, decimal tarifa, string estado)
        {
            if (numeroHabitacion <= 0)
            {
                throw new Exception("El número de habitación debe ser mayor que cero");
            }

            if (capacidad <= 0)
            {
                throw new Exception("La capacidad debe ser mayor que cero");
            }

            if (tarifa <= 0)
            {
                throw new Exception("La tarifa debe ser mayor que cero");
            }

            if (string.IsNullOrWhiteSpace(tipo))
            {
                throw new Exception("El tipo de habitación no puede estar vacío");
            }

            IdHabitacion = idHabitacion;
            NumeroHabitacion = numeroHabitacion;
            Tipo = tipo;
            Capacidad = capacidad;
            Tarifa = tarifa;
            Estado = estado;
        }

        // Cada tipo de habitación calcula su tarifa por noche (polimorfismo)
        public abstract decimal CalcularTarifaNoche();

        public string ObtenerDescripcion()
        {
            return "Habitación " + NumeroHabitacion + " - " + Tipo + " (capacidad " + Capacidad + ")";
        }

        public override string ToString()
        {
            return ObtenerDescripcion();
        }
    }
}
