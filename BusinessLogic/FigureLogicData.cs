using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class FigureLogicData
    {
        private string[] UniverseList = new string[] { "Marvel", "DC", "Anime", "Game" };
        private string[] SeriesList = new string[] { "", "Серия", "Персонаж" };

        private double BaseChance = 0.85;

        /// <summary>
        /// Метод возвращающий список доступных вселенных
        /// </summary>
        /// <returns>список вселенных</returns>
        public string[] ReadUniverse()
        {
            return UniverseList;
        }

        /// <summary>
        /// Метод возвращающий список ключей по которым можно группировать объекты
        /// </summary>
        /// <returns>список названий ключей</returns>
        public string[] ReadGroupList()
        {
            return SeriesList;
        }
        

        /// <summary>
        /// Метод рассчета шанса выигрыша
        /// </summary>
        /// <param name="coef">коэффицент</param>
        /// <returns>доля победы</returns>
        public decimal CalcChance(decimal coef)
        {
            return (decimal)BaseChance / coef;
        }

    }
}
