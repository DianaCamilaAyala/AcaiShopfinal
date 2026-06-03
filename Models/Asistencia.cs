namespace AcaiShop.Models
{
    public class Asistencia
    {
        public int Id { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
        public DateTime FechaHoraIngreso { get; set; } = DateTime.Now;
        public DateTime? FechaHoraSalida { get; set; } // puede ser nulo si no ha salido turno
        
        // prop auto el estado
        public string Estado => FechaHoraSalida == null ? "Turno Activo" : "Turno Finalizado";
    }
}