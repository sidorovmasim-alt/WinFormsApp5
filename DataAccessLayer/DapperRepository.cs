using ClassLibrary1;
using Dapper;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer;
public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
{
    private string connectionString;
    private string tableName;
    private List<string> columns;

    /// <summary>
    /// Создаёт репозиторий, определяет имя таблицы и список колонок (все свойства, кроме Id),
    /// затем создаёт базу данных и таблицу, если их ещё нет.
    /// </summary>
    /// <param name="connectionString">Строка подключения.</param>
    public DapperRepository(string connectionString, string tableName)
    {
        this.connectionString = connectionString;
        this.tableName = tableName;

        columns = new List<string>();
        foreach (PropertyInfo property in typeof(T).GetProperties())
        {
            if (property.Name != "Id")
            {
                columns.Add(property.Name);
            }
        }
    }

    /// <summary>
    /// Добавляет сущность в таблицу и записывает в неё Id, который выдала база данных.
    /// </summary>
    /// <param name="obj">Сущность для добавления.</param>
    public void Create(T obj)
    {
        string names = "";
        string values = "";

        foreach (string column in columns)
        {
            if (names != "")
            {
                names += ", ";
                values += ", ";
            }
            names += column;
            values += "@" + column;
        }

        string sql = "INSERT INTO " + tableName + " (" + names + ") VALUES (" + values + "); " +
            "SELECT CAST(SCOPE_IDENTITY() AS int);";

        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            obj.Id = connection.ExecuteScalar<int>(sql, obj);
        }
    }

    /// <summary>
    /// Удаляет сущность по идентификатору.
    /// </summary>
    /// <param name="obj">сущность для удаления.</param>
    /// <returns>true, если сущность найдена и удалена; иначе false.</returns>
    public void Delete(T obj)
    {
        int id = obj.Id;
        string sql = "DELETE FROM " + tableName + " WHERE Id = @Id";

        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            int rows = connection.Execute(sql, new { Id = obj.Id });

        }
    }

    /// <summary>
    /// Возвращает все сущности из таблицы.
    /// </summary>
    /// <returns>Список всех сущностей.</returns>
    public List<T> ReadAll()
    {
        string sql = "SELECT * FROM " + tableName;

        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            return connection.Query<T>(sql).ToList();
        }
    }

    /// <summary>
    /// Ищет сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <returns>Найденная сущность или null.</returns>
    public T? ReadById(int id)
    {
        string sql = "SELECT * FROM " + tableName + " WHERE Id = @Id";

        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            return connection.QueryFirstOrDefault<T>(sql, new { Id = id });
        }
    }

    /// <summary>
    /// Обновляет все поля сущности в таблице.
    /// </summary>
    /// <param name="obj">Сущность с новыми данными.</param>
    /// <returns>true, если сущность найдена и обновлена; иначе false.</returns>
    public void Update(T obj)
    {
        string set = "";
        foreach (string column in columns)
        {
            if (set != "")
            {
                set += ", ";
            }
            set += column + " = @" + column;
        }

        string sql = "UPDATE " + tableName + " SET " + set + " WHERE Id = @Id";

        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            int rows = connection.Execute(sql, obj);
        }
    }
}
