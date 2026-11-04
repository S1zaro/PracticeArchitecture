using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IRepository<T> where T : IDomainObject
    {
        /// <summary>
        /// Метод добавления
        /// </summary>
        /// <param name="obj">обьект, который добавляют</param>
        void Create(T obj);

        /// <summary>
        /// Метод удаление
        /// </summary>
        /// <param name="obj">объект, который удаляют</param>
        void Delete(T obj);


        /// <summary>
        /// метод возвращающий все объекты из коллекции
        /// </summary>
        /// <returns>коллекция объектов</returns>
        IEnumerable<T> ReadAll();

        /// <summary>
        /// метод находящий объект по Id
        /// </summary>
        /// <param name="id">id объекта</param>
        /// <returns>объект из коллекции по Id</returns>
        T ReadById(int id);


        /// <summary>
        /// метод обновляющий данные объекта
        /// </summary>
        /// <param name="obj">объект на обновление</param>
        void Update(T obj);
    }
}
