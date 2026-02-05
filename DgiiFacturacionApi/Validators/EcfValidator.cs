using DgiiFacturacionApi.Data;
using DgiiFacturacionApi.Repositories;

namespace DgiiFacturacionApi.Validators;


// VALIDA EL PREFIJO, SEGUN LA LISTA DE PREFIJOS
public static class EcfValidator
{
    private static readonly string[] PrefijosValidos =
    {
        "E31", "E32", "E33", "E34"
    };

    public static (bool EsValido, string Codigo, string Mensaje) Validar(string ecf)
    {
        if (string.IsNullOrWhiteSpace(ecf) || string.IsNullOrEmpty(ecf))
            return (false, "DGII-01", "e-CF vacío");

        if (!ecf.StartsWith("E"))
            return (false, "DGII-02", "El e-CF debe iniciar con E");

        if (ecf.Length != 13)
            return (false, "DGII-03", "Longitud de e-CF inválida");

        var prefijo = ecf.Substring(0, 3);
        if (!PrefijosValidos.Contains(prefijo))
            return (false, "DGII-04", $"Prefijo {prefijo} no autorizado");

        var secuencia = ecf.Substring(3);
        if (!long.TryParse(secuencia, out _))
            return (false, "DGII-05", "La secuencia del e-CF debe ser numérica");

       

        var repo = new FacturaRepository();

        if (repo.ObtenerPorEcf(ecf) != null)
            return (false, "DGII-06", "e-CF duplicado");
        return (true, "DGII-00", "e-CF válido");
    }


     public static (bool EsValido, string Codigo, string Mensaje) Validar_dgii(string ecf)
    {
        if (string.IsNullOrWhiteSpace(ecf) || string.IsNullOrEmpty(ecf))
            return (false, "DGII-01", "e-CF vacío");

        if (!ecf.StartsWith("E"))
            return (false, "DGII-02", "El e-CF debe iniciar con E");

        if (ecf.Length != 13)
            return (false, "DGII-03", "Longitud de e-CF inválida");

        var prefijo = ecf.Substring(0, 3);
        if (!PrefijosValidos.Contains(prefijo))
            return (false, "DGII-04", $"Prefijo {prefijo} no autorizado");

        var secuencia = ecf.Substring(3);
        if (!long.TryParse(secuencia, out _))
            return (false, "DGII-05", "La secuencia del e-CF debe ser numérica");

        return (true, "DGII-00", "e-CF válido");
    }
}
