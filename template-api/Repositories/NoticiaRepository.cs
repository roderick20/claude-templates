using Dapper;
using Microsoft.Data.SqlClient;
using TemplateApi.Models;

namespace TemplateApi.Repositories;

public interface INoticiaRepository
{
    Task<IEnumerable<Noticia>> GetAllAsync();
    Task<Noticia?> GetByIdAsync(int id);
    Task<Noticia?> GetByUniqueIdAsync(Guid uniqueId);
    Task<int> CreateAsync(Noticia noticia);
    Task<bool> UpdateAsync(Noticia noticia);
    Task<bool> DeleteAsync(int id);
    Task<bool> DeleteByUniqueIdAsync(Guid uniqueId);
}

public class NoticiaRepository : INoticiaRepository
{
    private readonly string _connectionString;

    public NoticiaRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new ArgumentNullException(nameof(configuration));
    }

    public async Task<IEnumerable<Noticia>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT Id, UniqueId, Titulo, Resumen, Contenido, Imagen,
                   Visible, Fecha, Created, Author, Modified, Editor
            FROM Noticias
            ORDER BY Created DESC";

        return await connection.QueryAsync<Noticia>(sql);
    }

    public async Task<Noticia?> GetByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT Id, UniqueId, Titulo, Resumen, Contenido, Imagen,
                   Visible, Fecha, Created, Author, Modified, Editor
            FROM Noticias
            WHERE Id = @Id";

        return await connection.QueryFirstOrDefaultAsync<Noticia>(sql, new { Id = id });
    }

    public async Task<Noticia?> GetByUniqueIdAsync(Guid uniqueId)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT Id, UniqueId, Titulo, Resumen, Contenido, Imagen,
                   Visible, Fecha, Created, Author, Modified, Editor
            FROM Noticias
            WHERE UniqueId = @UniqueId";

        return await connection.QueryFirstOrDefaultAsync<Noticia>(sql, new { UniqueId = uniqueId });
    }

    public async Task<int> CreateAsync(Noticia noticia)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            INSERT INTO Noticias (UniqueId, Titulo, Resumen, Contenido, Imagen,
                                  Visible, Fecha, Created, Author, Modified, Editor)
            VALUES (@UniqueId, @Titulo, @Resumen, @Contenido, @Imagen,
                    @Visible, @Fecha, @Created, @Author, @Modified, @Editor);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await connection.ExecuteScalarAsync<int>(sql, noticia);
    }

    public async Task<bool> UpdateAsync(Noticia noticia)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            UPDATE Noticias
            SET Titulo = @Titulo,
                Resumen = @Resumen,
                Contenido = @Contenido,
                Imagen = @Imagen,
                Visible = @Visible,
                Fecha = @Fecha,
                Modified = @Modified,
                Editor = @Editor
            WHERE UniqueId = @UniqueId";

        var rowsAffected = await connection.ExecuteAsync(sql, noticia);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = "DELETE FROM Noticias WHERE Id = @Id";

        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByUniqueIdAsync(Guid uniqueId)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = "DELETE FROM Noticias WHERE UniqueId = @UniqueId";

        var rowsAffected = await connection.ExecuteAsync(sql, new { UniqueId = uniqueId });
        return rowsAffected > 0;
    }
}
