using ClassLibrary1;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T>
    where T : class, IDomainObject, new()
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public EntityRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        /// <summary>
        /// Добавляет в БД новый объект
        /// </summary>
        /// <param name="obj"> Объект для добавления</param>
        public void Create(T obj)
        {
            _dbSet.Add(obj);
            _context.SaveChanges();
        }
        /// <summary>
        /// Возвращает  данные о всех объектах в БД
        /// </summary>
        /// <returns></returns>
        public List<T> ReadAll()
        {
            return _dbSet.AsNoTracking().ToList();
        }
        /// <summary>
        /// Возвращает объект из БД по его Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public T ReadById(int id)
        {
            
            if (_dbSet.Find(id) == null)
            {
                throw new KeyNotFoundException($"{typeof(T).Name} с Id={id} не найден");
            }

            else
            {
                return _dbSet.Find(id);
            }
        }
        /// <summary>
        /// Обновляет данные об объете в БД
        /// </summary>
        /// <param name="obj"> Объект для обновления</param>
        public void Update(T obj)
        {
            _dbSet.Update(obj);
            _context.SaveChanges();
        }
        /// <summary>
        /// Удаляет объект в БД
        /// </summary>
        /// <param name="obj"> Объект для удаления</param>
        public void Delete(T obj)
        {
            _dbSet.Remove(obj);
            _context.SaveChanges();
        }
    }
}
