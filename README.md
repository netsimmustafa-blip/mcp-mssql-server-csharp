# MSSQL MCP Server (C#)

Bu proje, Model Context Protocol (MCP) üzerinden herhangi bir Microsoft SQL Server (MSSQL) veritabanına erişim sağlamak için geliştirilmiş bir C# sunucusudur.

## Özellikler

Sunucu aşağıdaki araçları (tools) sağlar:

1.  **list_tables**: Veritabanındaki tüm tabloları şema bilgisiyle birlikte listeler.
2.  **describe_table**: Belirtilen bir tablonun kolon isimlerini ve veri tiplerini döndürür.
3.  **execute_query**: Salt okunur (yalnızca `SELECT`) SQL sorguları çalıştırır ve sonuçları tablo formatında döndürür.

## Gereksinimler

*   .NET 8.0 SDK veya üzeri
*   Erişilebilir bir MSSQL Veritabanı

## Kurulum ve Çalıştırma

1.  Projeyi klonlayın veya indirin.
2.  Proje dizinine gidin:
    ```bash
    cd McpMssqlServer
    ```
3.  Projeyi derleyin:
    ```bash
    dotnet build
    ```
4.  Sunucuyu çalıştırın:
    ```bash
    dotnet run
    ```

## MCP Yapılandırması (Claude Desktop vb.)

Claude Desktop gibi bir MCP istemcisi kullanıyorsanız, `claude_desktop_config.json` dosyanıza aşağıdaki yapılandırmayı ekleyebilirsiniz:

```json
{
  "mcpServers": {
    "mssql": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:/path/to/McpMssqlServer/McpMssqlServer.csproj"
      ]
    }
  }
}
```

## Kullanılan Teknolojiler

*   **ModelContextProtocol**: Resmi C# MCP SDK.
*   **Microsoft.Data.SqlClient**: Modern MSSQL bağlantı kütüphanesi.
*   **Microsoft.Extensions.Hosting**: .NET Generic Host desteği.
