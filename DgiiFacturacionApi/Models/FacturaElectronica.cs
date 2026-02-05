namespace DgiiFacturacionApi.Models;

public class FacturaElectronica
{
    public string RncEmisor { get; set; }
    public string RncReceptor { get; set; }
    public string Ecf { get; set; }
    public DateTime FechaEmision { get; set; }
    public decimal MontoTotal { get; set; }
    public decimal Itbis { get; set; }
    public string Estado { get; set; }
}
