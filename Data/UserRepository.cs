using System;
using System.Threading;
using System.Threading.Tasks;
using FrutyPack.Models;
using Microsoft.Data.SqlClient;

namespace FrutyPack.Data;

public sealed class UserRepository(string connectionString)
{
    private readonly string _connectionString = !string.IsNullOrWhiteSpace(connectionString) ?
        connectionString :
        throw new ArgumentException("La cadena de conexion no puede estar vacia.", nameof(connectionString));

    public async Task<UserAuth?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(TimeSpan.FromSeconds(15));

        const string sql = """
                           SELECT TOP (1) Correo, PasswordHash
                           FROM dbo.Usuarios
                           WHERE Correo = @Correo;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cts.Token);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Correo", System.Data.SqlDbType.NVarChar, 128).Value = email;
        
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cts.Token);
        if (!await reader.ReadAsync(cts.Token))
            return null;
        
        string emailDb = reader.GetString(0);
        string passwordHashDb = reader.GetString(1);
        
        return new UserAuth(emailDb, passwordHashDb);
    }
}