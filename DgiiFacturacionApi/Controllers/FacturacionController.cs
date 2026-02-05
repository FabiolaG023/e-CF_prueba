using DgiiFacturacionApi.Models;
using DgiiFacturacionApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DgiiFacturacionApi.Controllers;

[ApiController]
[Route("api/facturacion")]
public class FacturacionController : ControllerBase
{
    private readonly FacturacionService _service;

    public FacturacionController()
    {
        _service = new FacturacionService();
    }

    [HttpPost("enviar")]
    public IActionResult EnviarFactura([FromBody] FacturaElectronica factura)
    {
        var respuesta = _service.ProcesarFactura(factura);
        return Ok(respuesta);
    }

    [HttpGet("consultar/{ecf}")]
    public IActionResult Consultar(string ecf)
    {
        var factura = _service.ConsultarPorEcf(ecf);

        if (factura == null)
            return NotFound("Factura no encontrada");

        return Ok(factura);
    }


// SIMULAR RESPUESTAS DE LA DGII

    [HttpPost("recibir")]
    public IActionResult Recibir([FromBody] FacturaElectronica factura)
    {
        var respuesta = _service.RecibirFactura(factura);
        return Ok(respuesta);
    }

    [HttpPost("validar/{ecf}")]
    public IActionResult Validar(string ecf)
    {
        var respuesta = _service.ValidarFactura(ecf);
        return Ok(respuesta);
    }

    [HttpPost("aprobar/{ecf}")]
    public IActionResult Aprobar(string ecf)
    {
        var respuesta = _service.AprobarFactura(ecf);
        return Ok(respuesta);
    }



}
