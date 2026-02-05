//using DgiiFacturacionApi.Data;
using DgiiFacturacionApi.Models;
using DgiiFacturacionApi.Validators;
using DgiiFacturacionApi.Repositories;


namespace DgiiFacturacionApi.Services;

public class FacturacionService
{

    private readonly FacturaRepository _repo = new();
    private readonly FacturaRepository _repositori = new();

    public RespuestaDGII ProcesarFactura(FacturaElectronica factura)
    {
        var (esValido, codigo, mensaje) = EcfValidator.Validar(factura.Ecf);


        if ( !esValido)
        {
            return new RespuestaDGII
            {
                Estado = "RECHAZADO",
                Codigo = codigo,
                Mensaje = mensaje
            };
        }
         _repo.Insertar(factura);

        return new RespuestaDGII
        {
            Estado = "GUARDADO",
            Codigo = "DGII-00",
            Mensaje = "Comprobante recibido correctamente"
        };
    }

    public FacturaElectronica? ConsultarPorEcf(string ecf)
    {
         return _repo.ObtenerPorEcf(ecf);
    }

// SIMULAR RESPUESTAS DE LA DGII

    public RespuestaDGII RecibirFactura(FacturaElectronica factura)
    {
        _repo.InsertarRecibido(factura);

        return new RespuestaDGII
        {
            Estado = "RECIBIDO",
            Codigo = "DGII-10",
            Mensaje = "Documento recibido por DGII"
        };
    }

    public RespuestaDGII ValidarFactura(string ecf)
    {
        var factura = _repo.ObtenerPorEcf(ecf);

        if (factura == null)
            return new RespuestaDGII
            {
                Estado = "RECHAZADO",
                Codigo = "DGII-11",
                Mensaje = "Factura no encontrada"
            };
        
        var (esValido, codigo, mensaje) = EcfValidator.Validar_dgii(ecf);

        if (!esValido)
        {
            _repo.ActualizarEstado(ecf, "RECHAZADO");
            _repositori.ActualizarEstadoDgii(ecf, "RECHAZADO");

            return new RespuestaDGII
            {
                Estado = "RECHAZADO",
                Codigo = codigo,
                Mensaje = mensaje
            };
        }

        _repo.ActualizarEstado(ecf, "VALIDADO");
        _repositori.ActualizarEstadoDgii(ecf, "VALIDADO");

        return new RespuestaDGII
        {
            Estado = "VALIDADO",
            Codigo = "DGII-20",
            Mensaje = "Documento validado correctamente"
        };
    }

    public RespuestaDGII AprobarFactura(string ecf)
    {
        var factura = _repo.ObtenerPorEcf(ecf);

        if (factura == null || factura.Estado != "VALIDADO")
            return new RespuestaDGII
            {
                Estado = "RECHAZADO",
                Codigo = "DGII-21",
                Mensaje = "Factura no validada"
            };

        _repo.ActualizarEstado(ecf, "APROBADO");
        _repositori.ActualizarEstadoDgii(ecf, "APROBADO");

        return new RespuestaDGII
        {
            Estado = "APROBADO",
            Codigo = "DGII-00",
            Mensaje = "e-CF aprobado por DGII"
        };
    }











}
