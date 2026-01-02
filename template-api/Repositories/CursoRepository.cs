using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using TemplateApi.Models;
using TemplateApi.Util;

namespace TemplateApi.Repositories
{
    public interface ICursoRepository
    {
        Task<Response<IEnumerable<Curso>>> GetAll();
        Task<Response<Curso?>> GetById(int id);
        Task<Response<Curso?>> GetByUniqueId(Guid uniqueId);
        Task<Response<int>> Create(Curso entity);
        Task<Response<int>> Update(Curso entity);
        Task<Response<int>> Delete(int id);
        Task<Response<int>> DeleteByUniqueId(Guid uniqueId);
    }

    public class CursoRepository : ICursoRepository
    {
        private readonly IDbConnection _connection;

        public CursoRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<Response<IEnumerable<Curso>>> GetAll()
        {
            var response = new Response<IEnumerable<Curso>>();
            var query = "SELECT * FROM Curso";
            try
            {
                response.data = await _connection.QueryAsync<Curso>(query);
                response.success = true;
            }
            catch (SqlException ex)
            {
                response.message = $"Error en la base de datos: {ex.Message}";
            }
            catch (Exception ex)
            {
                response.message = $"Ocurrió un error inesperado: {ex.Message}";
            }
            return response;
        }

        public async Task<Response<Curso?>> GetById(int id)
        {
            var response = new Response<Curso?>();
            var query = "SELECT * FROM Curso WHERE Id = @Id";
            try
            {
                response.data = await _connection.QueryFirstOrDefaultAsync<Curso>(query, new { Id = id });
                response.success = true;
            }
            catch (SqlException ex)
            {
                response.message = $"Error en la base de datos: {ex.Message}";
            }
            catch (Exception ex)
            {
                response.message = $"Ocurrió un error inesperado: {ex.Message}";
            }
            return response;
        }

        public async Task<Response<Curso?>> GetByUniqueId(Guid uniqueId)
        {
            var response = new Response<Curso?>();
            var query = "SELECT * FROM Curso WHERE UniqueId = @UniqueId";
            try
            {
                response.data = await _connection.QueryFirstOrDefaultAsync<Curso>(query, new { UniqueId = uniqueId });
                response.success = true;
            }
            catch (SqlException ex)
            {
                response.message = $"Error en la base de datos: {ex.Message}";
            }
            catch (Exception ex)
            {
                response.message = $"Ocurrió un error inesperado: {ex.Message}";
            }
            return response;
        }

        public async Task<Response<int>> Create(Curso entity)
        {
            var response = new Response<int>();
            var query = @"INSERT INTO Curso
                        (UniqueId, Titulo, Resumen, Contenido, Imagen, Visible, Fecha, Created, Author, Modified, Editor)
                         VALUES (@UniqueId, @Titulo, @Resumen, @Contenido, @Imagen, @Visible, @Fecha, @Created, @Author, @Modified, @Editor)";
            try
            {
                response.data = await _connection.ExecuteAsync(query, entity);
                response.success = true;
            }
            catch (SqlException ex)
            {
                response.message = $"Error en la base de datos: {ex.Message}";
            }
            catch (Exception ex)
            {
                response.message = $"Ocurrió un error inesperado: {ex.Message}";
            }
            return response;
        }

        public async Task<Response<int>> Update(Curso entity)
        {
            var response = new Response<int>();
            var query = @"UPDATE Curso
                         SET Titulo = @Titulo, Resumen = @Resumen, Contenido = @Contenido, Imagen = @Imagen, Visible = @Visible, Fecha = @Fecha, Modified = @Modified, Editor = @Editor
                         WHERE Id = @Id";
            try
            {
                response.data = await _connection.ExecuteAsync(query, entity);
                response.success = true;
            }
            catch (SqlException ex)
            {
                response.message = $"Error en la base de datos: {ex.Message}";
            }
            catch (Exception ex)
            {
                response.message = $"Ocurrió un error inesperado: {ex.Message}";
            }
            return response;
        }

        public async Task<Response<int>> DeleteByUniqueId(Guid uniqueId)
        {
            var response = new Response<int>();
            var query = "DELETE FROM Curso WHERE UniqueId = @UniqueId";
            try
            {
                response.data = await _connection.ExecuteAsync(query, new { UniqueId = uniqueId });
                response.success = true;
            }
            catch (SqlException ex)
            {
                response.message = $"Error en la base de datos: {ex.Message}";
            }
            catch (Exception ex)
            {
                response.message = $"Ocurrió un error inesperado: {ex.Message}";
            }
            return response;
        }

        public async Task<Response<int>> Delete(int id)
        {
            var response = new Response<int>();
            var query = "DELETE FROM Curso WHERE Id = @Id";
            try
            {
                response.data = await _connection.ExecuteAsync(query, new { Id = id });
                response.success = true;
            }
            catch (SqlException ex)
            {
                response.message = $"Error en la base de datos: {ex.Message}";
            }
            catch (Exception ex)
            {
                response.message = $"Ocurrió un error inesperado: {ex.Message}";
            }
            return response;
        }
    }
}
