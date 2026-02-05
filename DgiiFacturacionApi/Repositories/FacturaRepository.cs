using DgiiFacturacionApi.Models;
using DgiiFacturacionApi.Data;
using Microsoft.Data.Sqlite;

namespace DgiiFacturacionApi.Repositories;

// LLAMADAS A LA BD
public class FacturaRepository
{

    private static string GetSafeString(SqliteDataReader r, int i)
    => r.IsDBNull(i) ? string.Empty : r.GetString(i);

private static decimal GetSafeDecimal(SqliteDataReader r, int i)
    => r.IsDBNull(i) ? 0 : r.GetDecimal(i);

private static DateTime GetSafeDate(SqliteDataReader r, int i)
    => r.IsDBNull(i) ? DateTime.MinValue : r.GetDateTime(i);


    public void Insertar(FacturaElectronica factura)
    {
        using var conn = SqliteDb.GetConnection();
        var cmd = conn.CreateCommand();

        cmd.CommandText =
        """
        INSERT INTO facturas_electronicas
        (rnc_emisor, rnc_receptor, ecf, fecha_emision, monto_total, itbis, estado)
        VALUES
        (@rncEmisor, @rncReceptor, @ecf, @fecha, @monto, @itbis, @estado);
        """;

        cmd.Parameters.AddWithValue("@rncEmisor", factura.RncEmisor);
        cmd.Parameters.AddWithValue("@rncReceptor", factura.RncReceptor);
        cmd.Parameters.AddWithValue("@ecf", factura.Ecf);
        cmd.Parameters.AddWithValue("@fecha", factura.FechaEmision.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@monto", factura.MontoTotal);
        cmd.Parameters.AddWithValue("@itbis", factura.Itbis);
       // cmd.Parameters.AddWithValue("@estado", "APROBADO");
        cmd.Parameters.AddWithValue("@estado", "GUARDADO");


        cmd.ExecuteNonQuery();
    }

   public FacturaElectronica? ObtenerPorEcf(string ecf)
{
    using var conn = SqliteDb.GetConnection();
    using var cmd = conn.CreateCommand();

    cmd.CommandText =
    """
    SELECT rnc_emisor,
           rnc_receptor,
           ecf,
           fecha_emision,
           monto_total,
           itbis,
           estado
    FROM facturas_electronicas
    WHERE ecf = @ecf;
    """;

    cmd.Parameters.AddWithValue("@ecf", ecf);

    using var reader = cmd.ExecuteReader();

    // 👈 CLAVE: si no hay fila, salir
    if (!reader.Read())
        return null;

    return new FacturaElectronica
    {
        RncEmisor = GetSafeString(reader, 0),
        RncReceptor = GetSafeString(reader, 1),
        Ecf = GetSafeString(reader, 2),
        FechaEmision = GetSafeDate(reader, 3),
        MontoTotal = GetSafeDecimal(reader, 4),
        Itbis = GetSafeDecimal(reader, 5),
        Estado = GetSafeString(reader, 6)
    };
}


    public void ActualizarEstado(string ecf, string estado)
        {
            using var conn = SqliteDb.GetConnection();
            var cmd = conn.CreateCommand();

            cmd.CommandText =
            """
            UPDATE facturas_electronicas
            SET estado = @estado
            WHERE ecf = @ecf;
            """;

            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@ecf", ecf);

            cmd.ExecuteNonQuery();
        }


    public void ActualizarEstadoDgii(string ecf, string estado)
    {
        using var conn = SqliteDb.GetConnection();
        var cmd = conn.CreateCommand();

        cmd.CommandText =
        """
        UPDATE facturas_dgii
        SET estado = @estado
        WHERE ecf = @ecf;
        """;

        cmd.Parameters.AddWithValue("@estado", estado);
        cmd.Parameters.AddWithValue("@ecf", ecf);

        cmd.ExecuteNonQuery();
    }


// SIMULAR RESPUESTAS DE LA DGII

    public void InsertarRecibido(FacturaElectronica factura)
{
    using var conn = SqliteDb.GetConnection();
    var cmd = conn.CreateCommand();

    cmd.CommandText =
    """
    INSERT INTO facturas_dgii
    (rnc_emisor, rnc_receptor, ecf, fecha_emision, monto_total, itbis, estado)
    VALUES
    (@rncEmisor, @rncReceptor, @ecf, @fecha, @monto, @itbis, 'RECIBIDO');
    """;

    cmd.Parameters.AddWithValue("@rncEmisor", factura.RncEmisor);
    cmd.Parameters.AddWithValue("@rncReceptor", factura.RncReceptor);
    cmd.Parameters.AddWithValue("@ecf", factura.Ecf);
    cmd.Parameters.AddWithValue("@fecha", factura.FechaEmision.ToString("yyyy-MM-dd"));
    cmd.Parameters.AddWithValue("@monto", factura.MontoTotal);
    cmd.Parameters.AddWithValue("@itbis", factura.Itbis);

    cmd.ExecuteNonQuery();
}






}
