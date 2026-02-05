using Microsoft.Data.Sqlite;

namespace DgiiFacturacionApi.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using var connection = SqliteDb.GetConnection();

        var cmd = connection.CreateCommand();
        cmd.CommandText =
        """
        CREATE TABLE IF NOT EXISTS facturas_electronicas (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            rnc_emisor TEXT NOT NULL,
            rnc_receptor TEXT NOT NULL,
            ecf TEXT NOT NULL UNIQUE,
            fecha_emision TEXT NOT NULL,
            monto_total REAL NOT NULL,
            itbis REAL NOT NULL,
            estado TEXT NOT NULL
        );
        """;

        cmd.ExecuteNonQuery();
    }


    public static void DGGI_table()
    {

         using var connection = SqliteDb.GetConnection();

        var cmd = connection.CreateCommand();
        cmd.CommandText =
        """
        CREATE TABLE IF NOT EXISTS facturas_dgii (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            rnc_emisor TEXT NOT NULL,
            rnc_receptor TEXT NOT NULL,
            ecf TEXT NOT NULL UNIQUE,
            fecha_emision TEXT NOT NULL,
            monto_total REAL NOT NULL,
            itbis REAL NOT NULL,
            estado TEXT NOT NULL
        );
        """;

        cmd.ExecuteNonQuery();
        
    }
}
