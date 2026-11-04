using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class SumCollectionConsole
    {
        private ILogic logic;
        public SumCollectionConsole(ILogic logic)
        {
            this.logic = logic;        
        }
        
        /// <summary>
        /// Метод получающий словарь фигурок для рассчета стоимости
        /// </summary>
        public void AllSumCollectionMenu()
        {
            Dictionary<string, decimal> sumList = logic.SumCollectionFigure();
            ConsoleMenu.SumCollectMenu(sumList);
            ConsoleKey key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Escape)
            {
                return;
            }
        }
    }
}
