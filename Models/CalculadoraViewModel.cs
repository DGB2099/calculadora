namespace CalculadoraWeb.Models;

public class CalculadoraViewModel
{
    public double? Numero1 { get; set; }
    public double? Numero2 { get; set; }
    public string Operacion { get; set; } = "Suma";
    public double? Resultado { get; set; }
    public string? MensajeError { get; set; }
    public List<string> Historial { get; set; } = new List<string>();
}
