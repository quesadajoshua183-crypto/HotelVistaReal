namespace HotelVistaReal.Entidades
{
    // Patrón Factory: una sola clase decide qué tipo de habitación se crea
    // (la Suite es una clase hija distinta; las demás usan HabitacionEstandar)
    public static class HabitacionFactory
    {
        public static Habitacion Crear(int id, int numero, string tipo, int capacidad, decimal tarifa, string estado)
        {
            if (tipo == "Suite")
            {
                return new HabitacionSuite(id, numero, tipo, capacidad, tarifa, estado);
            }

            return new HabitacionEstandar(id, numero, tipo, capacidad, tarifa, estado);
        }
    }
}
