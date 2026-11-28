using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using CalculadoraWeb.Models;

namespace CalculadoraWeb.Controllers;

public class HomeController : Controller
{
    private static List<string> _historial = new List<string>();

    [HttpGet]
    public IActionResult Index()
    {
        var model = new CalculadoraViewModel
        {
            Historial = _historial
        };
        return View(model);
    }

    [HttpPost]
    public IActionResult Index(CalculadoraViewModel model, string accion)
    {
        if (accion == "AC")
        {
            _historial.Clear();
            return RedirectToAction(nameof(Index));
        }

        if (!model.Numero1.HasValue || !model.Numero2.HasValue)
        {
            model.MensajeError = "Por favor ingrese ambos números para calcular.";
            model.Historial = _historial;
            return View(model);
        }

        var calc = new Calculadora
        {
            Numero1 = model.Numero1.Value,
            Numero2 = model.Numero2.Value
        };

        string simbolo = "";
        double resultado = 0;

        try
        {
            switch (model.Operacion)
            {
                case "Suma":
                    simbolo = "+";
                    resultado = calc.Sumar();
                    break;
                case "Resta":
                    simbolo = "-";
                    resultado = calc.Restar();
                    break;
                case "Multiplicacion":
                    simbolo = "x";
                    resultado = calc.Multiplicar();
                    break;
                case "Division":
                    simbolo = "/";
                    if (calc.Numero2 == 0)
                    {
                        model.MensajeError = "No se puede dividir entre cero.";
                        model.Historial = _historial;
                        return View(model);
                    }
                    resultado = calc.Dividir();
                    break;
                default:
                    model.MensajeError = "Operación no válida.";
                    model.Historial = _historial;
                    return View(model);
            }

            model.Resultado = resultado;

            string horaActual = DateTime.Now.ToString("HH:mm:ss");
            string registro = $"{horaActual} -> {calc.Numero1} {simbolo} {calc.Numero2} = {resultado}";
            
            _historial.Insert(0, registro);
        }
        catch (Exception ex)
        {
            model.MensajeError = $"Error en el cálculo: {ex.Message}";
        }

        model.Historial = _historial;
        return View(model);
    }

    [HttpGet]
    public IActionResult ExportarCSV()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Hora,Operacion,Resultado");

        foreach (var item in _historial)
        {
            var partes = item.Split(" -> ");
            if (partes.Length == 2)
            {
                string hora = partes[0];
                var subpartes = partes[1].Split(" = ");
                string operacion = subpartes.Length > 0 ? subpartes[0] : "";
                string resultado = subpartes.Length > 1 ? subpartes[1] : "";
                sb.AppendLine($"\"{hora}\",\"{operacion}\",\"{resultado}\"");
            }
            else
            {
                sb.AppendLine($"\"{item}\",\"\", \"\"");
            }
        }

        byte[] archivoBytes = Encoding.UTF8.GetBytes(sb.ToString());
        string nombreArchivo = $"Historial_Calculadora_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        return File(archivoBytes, "text/csv", nombreArchivo);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
