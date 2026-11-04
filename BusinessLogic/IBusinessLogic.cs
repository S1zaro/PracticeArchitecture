using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public interface IBusinessLogic
    {
       
        /// <summary>
        /// Метод группирующий фигурки по значению
        /// </summary>
        /// <param name="groupValue">параметр группировки</param>
        /// <returns>Словарь с группами</returns>
        Dictionary<string, List<Figure>> GroupFigure(string groupValue);


        /// <summary>
        /// Метод рассчитывающий стоимость коллекции фигурок
        /// </summary>
        /// <returns>словарь с стоимостью фигурок по вселенным</returns>
        Dictionary<string, decimal> SumCollectionFigure(FigureLogicData data);


        /// <summary>
        /// Метод улучшающий цену фигурки
        /// </summary>
        /// <param name="id">ID фигурки</param>
        /// <param name="coef">коэффицент улучшения цены</param>
        /// <returns>результат улучшения(выигрыш,проигрыш)</returns>
        bool UpgradeFigure(int id, decimal coef, bool flag);

    }
}
