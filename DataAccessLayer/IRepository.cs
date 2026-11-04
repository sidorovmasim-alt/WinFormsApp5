namespace DataAccessLayer.Repositories;
using ClassLibrary1;
using Microsoft.EntityFrameworkCore;
public interface IRepository<T> where T : IDomainObject 
{
    /// <summary>
    /// Метод для добавления записи в БД
    /// </summary>
    /// <param name="obj"> Объект для добавления</param>
    void Create(T obj);
    /// <summary>
    /// Метод для получения всех данных из БД.
    /// </summary>
    /// <returns></returns>
    List<T> ReadAll();
    /// <summary>
    /// получение объекта по его ID
    /// </summary>
    /// <param name="id"> Id искомого объекта</param>
    /// <returns></returns>
    T ReadById(int id);
    /// <summary>
    /// Метод для обновления даннных в БД
    /// </summary>
    /// <param name="obj"> Объект для обновления</param>
    void Update(T obj);
    /// <summary>
    /// Мнтод для удаления объекта из базы данных по Id
    /// </summary>
    /// <param name="id"> id удаляемого объекта</param>
    /// <returns></returns>
    void Delete(T obj);
}
