namespace AppEmpleoApi.Models
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public decimal Sueldo { get; set; } = decimal.Zero;
        public string FechaContrato { get; set; } = string.Empty;

    }
}
