namespace SmileTech.Models
{
    public class Cita
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }

        public int OdontologoId { get; set; }
        public Odontologo Odontologo { get; set; }

        public DateTime FechaHora { get; set; }

        public int DuracionMinutos { get; set; } = 30;

        // Estado: Pendiente, Confirmada, EnCurso, Atendida, Cancelada, NoAsistio
        public string Estado { get; set; } = "Pendiente";

        public string Motivo { get; set; }

        public string Observaciones { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaModificacion { get; set; }

        public bool Activo { get; set; } = true;
    }
}
