namespace SmileTech.Models
{
    public class HorarioOdontologo
    {
        public int Id { get; set; }

        public int OdontologoId { get; set; }
        public Odontologo Odontologo { get; set; }

        public DayOfWeek DiaSemana { get; set; }  // Lunes, Martes, etc.

        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        public bool Activo { get; set; } = true;
    }
}
