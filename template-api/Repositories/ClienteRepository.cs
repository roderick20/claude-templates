using Dapper;
using Microsoft.Data.SqlClient;
using TemplateApi.Models;

namespace TemplateApi.Repositories;

public interface IClienteRepository
{
    Task<IEnumerable<Cliente>> GetAllAsync();
    Task<Cliente?> GetByIdAsync(int id);
    Task<int> CreateAsync(Cliente cliente);
    Task<bool> UpdateAsync(Cliente cliente);
    Task<bool> DeleteAsync(int id);
}

public class ClienteRepository : IClienteRepository
{
    private readonly string _connectionString;

    public ClienteRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new ArgumentNullException(nameof(configuration));
    }

    public async Task<IEnumerable<Cliente>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT ClienteId, Nombre, Email, Telefono, FechaRegistro
            FROM Clientes
            ORDER BY FechaRegistro DESC";

        return await connection.QueryAsync<Cliente>(sql);
    }

    public async Task<Cliente?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT ClienteId, Nombre, Email, Telefono, FechaRegistro
            FROM Clientes
            WHERE ClienteId = @Id";

        return await connection.QueryFirstOrDefaultAsync<Cliente>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Cliente cliente)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            INSERT INTO Clientes (Nombre, Email, Telefono, FechaRegistro)
            VALUES (@Nombre, @Email, @Telefono, @FechaRegistro);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await connection.ExecuteScalarAsync<int>(sql, cliente);
    }

    public async Task<bool> UpdateAsync(Cliente cliente)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            UPDATE Clientes
            SET Nombre = @Nombre,
                Email = @Email,
                Telefono = @Telefono,
                FechaRegistro = @FechaRegistro
            WHERE ClienteId = @ClienteId";

        var rowsAffected = await connection.ExecuteAsync(sql, cliente);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = "DELETE FROM Clientes WHERE ClienteId = @Id";

        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}
