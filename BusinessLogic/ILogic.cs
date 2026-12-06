using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace BusinessLogic
{
    public interface ILogic<T> where T : class
    {
        event Action<EntityEventArgs> DataChanged;

        /// <summary>
        /// Метод возвращающий конфиг с данными для фигурок
        /// </summary>
        /// <returns>экземпляр класса</returns>
        FigureLogicData GetData();


        /// <summary>
        /// Метод находящий объект по ID
        /// </summary>
        /// <param name="id">Id объекта</param>
        /// <returns>объект</returns>
        Figure FindById(int id);

        /// <summary>
        /// Метод возращающий список всех объектов
        /// </summary>
        /// <returns>список объектов</returns>
        List<Figure> ReadFigures();

        /// <summary>
        /// Метод добавления фигурки
        /// </summary>
        /// <param name="entity">экземпляр фигурки на добавление</param>
        void FigureAdd(Figure entity);

        /// <summary>
        /// Метод удаления фигурки
        /// </summary>
        /// <param name="number">Id фигурки</param>
        void FigureRemove(int number);

        /// <summary>
        /// Метод изменения фигурки
        /// </summary>
        /// <param name="figure">измененая фигурка</param>
        void FigureUpdate(Figure figure);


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
