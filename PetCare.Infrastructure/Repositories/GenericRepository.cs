using System.Reflection;
using Dapper;
using PetCare.Application.Interfaces.Repositories;
using PetCare.Infrastructure.Persistence;

namespace PetCare.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly string _tableName;
    private readonly PropertyInfo[] _properties;
    private readonly PropertyInfo? _idProperty;

    public GenericRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
        _tableName = typeof(T).Name + "s";  // Pet -> Pets, Owner -> Owners
        _idProperty = typeof(T).GetProperty("Id");
        _properties = typeof(T).GetProperties()
            .Where(p => p.Name != "Id" && IsSimpleType(p.PropertyType) && p.CanWrite)  // asumimos PK Id autoincremental
            .ToArray();
    }

  
       private static bool IsSimpleType(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;

        return type.IsPrimitive ||
               type.IsEnum ||
               type == typeof(string) ||
               type == typeof(DateTime) ||
               type == typeof(decimal) ||
               type == typeof(Guid);
    }
    

    public async Task<T?> GetByIdAsync(int id)
    {
        var sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<T>(sql, new { Id = id });
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        var sql = $"SELECT * FROM {_tableName}";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<T>(sql);
    }

    // Si no vas a usarlo, puedes quitar este método del interface e implementación
    public async Task<IEnumerable<T>> FindAsync(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
    {
        // Implementación genérica con Expression -> SQL es compleja,
        // por ahora no la implementamos. Puedes lanzar excepción o quitar este método.
        throw new NotImplementedException("FindAsync no está implementado en GenericRepository.");
    }

    public async Task<int> AddAsync(T entity)
    {
        // Armamos un INSERT genérico basado en propiedades (sin Id)
        var columnNames = string.Join(", ", _properties.Select(p => p.Name));
        var paramNames = string.Join(", ", _properties.Select(p => "@" + p.Name));

        var sql = $@"
            INSERT INTO {_tableName} ({columnNames})
            VALUES ({paramNames});
            SELECT CAST(SCOPE_IDENTITY() AS int);";

        using var connection = _connectionFactory.CreateConnection();
        var id = await connection.ExecuteScalarAsync<int>(sql, entity);
        _idProperty?.SetValue(entity, id);
        return id;
    }

    public async Task UpdateAsync(T entity)
    {
        if (_idProperty == null)
            throw new InvalidOperationException($"La entidad {typeof(T).Name} no tiene propiedad 'Id'.");

        var idValue = _idProperty.GetValue(entity);
        if (idValue == null)
            throw new InvalidOperationException($"La entidad {typeof(T).Name} tiene Id nulo, no se puede actualizar.");

        // UPDATE genérico: SET Col1=@Col1, Col2=@Col2 ...
        var setClause = string.Join(", ", _properties.Select(p => $"{p.Name} = @{p.Name}"));

        var sql = $@"
            UPDATE {_tableName}
            SET {setClause}
            WHERE Id = @Id;";

        var parameters = new DynamicParameters(entity);
        parameters.Add("Id", idValue);
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(sql, parameters);
    }

    public async Task DeleteAsync(int id)
    {
        var sql = $"DELETE FROM {_tableName} WHERE Id = @Id;";
        using var connection = _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }
}
