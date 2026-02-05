using Microsoft.Data.Sqlite;

namespace DgiiFacturacionApi.Data;

public static class SqliteDb
{
    private static readonly string _connectionString =
        "Data Source=Data/dgii_facturacion.db";

    public static SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
