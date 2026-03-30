using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using ModelContextProtocol.Server;

namespace McpMssqlServer.Tools
{
    [McpServerToolType]
    public sealed class SqlTools
    {
        [McpServerTool, Description("Veritabanındaki tabloları listeler.")]
        public static async Task<string> ListTables([Description("MSSQL bağlantı dizesi.")] string connectionString)
        {
            var tables = new List<string>();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var schema = await connection.GetSchemaAsync("Tables");
                foreach (DataRow row in schema.Rows)
                {
                    tables.Add(row["TABLE_SCHEMA"].ToString() + "." + row["TABLE_NAME"].ToString());
                }
            }
            return string.Join("\n", tables);
        }

        [McpServerTool, Description("Belirtilen tablonun kolonlarını ve veri tiplerini listeler.")]
        public static async Task<string> DescribeTable(
            [Description("MSSQL bağlantı dizesi.")] string connectionString,
            [Description("Tablo adı (örneğin: dbo.Customers).")] string tableName)
        {
            var columns = new List<string>();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var cmd = new SqlCommand($"SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE (TABLE_SCHEMA + '.' + TABLE_NAME) = @tableName ORDER BY ORDINAL_POSITION", connection);
                cmd.Parameters.AddWithValue("@tableName", tableName);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        columns.Add($"{reader["COLUMN_NAME"]}: {reader["DATA_TYPE"]}");
                    }
                }
            }
            return string.Join("\n", columns);
        }

        [McpServerTool, Description("Salt okunur bir SQL sorgusu çalıştırır ve sonuçları döndürür.")]
        public static async Task<string> ExecuteQuery(
            [Description("MSSQL bağlantı dizesi.")] string connectionString,
            [Description("Çalıştırılacak SQL sorgusu (yalnızca SELECT ifadeleri).")] string query)
        {
            var results = new List<string>();
            if (!query.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            {
                return "Hata: Yalnızca SELECT sorguları desteklenmektedir.";
            }

            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var columnNames = new List<string>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            columnNames.Add(reader.GetName(i));
                        }
                        results.Add(string.Join("\t", columnNames));

                        while (await reader.ReadAsync())
                        {
                            var rowValues = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                rowValues.Add(reader[i]?.ToString() ?? "NULL");
                            }
                            results.Add(string.Join("\t", rowValues));
                        }
                    }
                }
            }
            return string.Join("\n", results);
        }
    }
}
