using BusinessLogic;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ConsoleApp
{
    public class UpgradeConsole
    {
        private ILogic logic;
        private ConsoleValidate validate;
        public UpgradeConsole(ILogic logic, ConsoleValidate validate)
        {
            this.logic = logic;
            this.validate = validate;
        }

        /// <summary>
        /// Метод улучшения фигурки
        /// </summary>
        /// <param name="figure">фигурка</param>
        public void Upgrade(Figure figure)
        {
            ConsoleMenu.UpgradeMenu(logic, figure, 1.5m);
            UpgradeChangeCoef(figure,out decimal coef);
            bool flagUpgrade = logic.UpgradeFigure(figure.Id, coef);
            Console.Clear();
            if (flagUpgrade)
            {
                Console.WriteLine("Улучшение прошло успешно!");
                Thread.Sleep(1000);
            }
            else
            {
                Console.WriteLine("Улучшение провалено(((");
                Thread.Sleep(1000);
            }
            
        }


        /// <summary>
        /// Метод для изменения пользователем коэффицента улучшения
        /// </summary>
        /// <param name="figure">фигурка</param>
        /// <param name="coef">окончательный коэффицент улучшения</param>
        public void UpgradeChangeCoef(Figure figure, out decimal coef)
        {
            coef = 1.5m;
            decimal chance = logic.GetData().CalcChance(coef) * 100;
            ConsoleKey key = ConsoleKey.A;
            while (key != ConsoleKey.Enter)
            {
                switch (key)
                {
                    case ConsoleKey.S:
                        coef -= 0.1m;
                        if (coef <= 1.4m)
                        {
                            coef = 2.5m;
                        }
                        break;
                    case ConsoleKey.W:
                        coef += 0.1m;
                        if (coef >= 2.6m)
                        {
                            coef = 1.5m;
                        }
                        break;
                    default:
                        break;
                }
                ConsoleMenu.UpgradeMenu(logic, figure, coef);
                chance = logic.GetData().CalcChance(coef) * 100;

                key = Console.ReadKey(true).Key;
            }
        }

        /// <summary>
        /// Метод выбора фигурки на улучшение
        /// </summary>
        public void UpgradeFigureMenu()
        {
            Console.Clear();
            Console.WriteLine("Выберите фигурку для улучшения");
            ConsoleMenu.ShowAllFigure(logic, logic.GetData().ReadGroupList()[0]);
            int num = validate.FigureIndexValid();

            Figure figure = logic.ReadFigures().Find(i => i.Id == num);

            Upgrade(figure);
            

        }
    }
}
