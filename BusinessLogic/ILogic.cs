using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace BusinessLogic
{
    public interface ILogic<T> where T : class
    {
        event Action<IEnumerable<T>> DataChanged;

        /// <summary>
        /// Метод возвращающий конфиг с данными для фигурок
        /// </summary>
        /// <returns>экземпляр класса</returns>
        FigureLogicData GetData();



        /// <summary>
        /// Метод возращающий список всех объектов
        /// </summary>
        /// <returns>список объектов</returns>
        List<Figure> ReadFigures();


        /// <summary>
        /// Метод добавления новых фигурок
        /// </summary>
        /// <param name="name">Название фигурки</param>
        /// <param name="universe">Вселенная фигурки</param>
        /// <param name="series">Серия фигурки</param>
        /// <param name="character">Имя персонажа-фигурки</param>
        /// <param name="price">Цена</param>
        void FigureAdd(string name, string universe, string series, string character);

        /// <summary>
        /// Метод удаления фигурки
        /// </summary>
        /// <param name="number">Id фигурки</param>
        void FigureRemove(int number);


        /// <summary>
        /// Метод изменения фигурки
        /// </summary>
        /// <param name="newName">Новое имя фигурки</param>
        /// <param name="newUniverse">Новая вселенная фигурки</param>
        /// <param name="newSeries">Новая серия фигурки</param>
        /// <param name="newCharacter">Новое имя персонажа фигурки</param>
        /// <param name="newPrice">Новая цена фигурки</param>
        void FigureUpdate(int Id, string newName, string newUniverse, string newSeries, string newCharacter, decimal newPrice);


        /// <summary>
        /// Метод вызывающий бизнес-функцию для группировки фигурок по значению
        /// </summary>
        /// <param name="groupValue">параметр группировки</param>
        /// <returns>Словарь с группами</returns>
        Dictionary<string, List<Figure>> GroupFigure(string groupValue);


        /// <summary>
        /// Метод вызывающий бинес-функцию для рассчета стоимости коллекции фигурок
        /// </summary>
        /// <returns>словарь с стоимостью фигурок по вселенным</returns>
        Dictionary<string, decimal> SumCollectionFigure();

        /// <summary>
        /// метод вызывающий бизнес-функцию для улучшение цены фигурки
        /// </summary>
        /// <param name="id">Id фигурки для улучшения</param>
        /// <param name="coef">коэфицент улучшения</param>
        /// <returns>результат улучшения(выигрыш,проигрыш)</returns>
        bool UpgradeFigure(int id, decimal coef);
    }
}
