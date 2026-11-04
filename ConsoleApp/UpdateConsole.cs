using BusinessLogic;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class UpdateConsole
    {
        private ILogic logic;
        private ConsoleValidate validate;
        public UpdateConsole(ILogic logic, ConsoleValidate validate)
        {
            this.logic = logic;
            this.validate = validate;
        }

        /// <summary>
        /// Метод обновляющий фигурку
        /// </summary>
        /// <param name="figure">Фигурка</param>
        public void UpdateFigure(Figure figure)
        {
            while (true)
            {
                try
                {
                    logic.FigureUpdate(figure.Id, figure.Name, figure.Universe, figure.Series, figure.Character, figure.Price);
                    return;
                }
                catch (ArgumentException)
                {
                    figure.Name = validate.StringValid("Имя занято, повторите: ");
                }
            }
        }

        /// <summary>
        /// Метод ввода данных для обновления
        /// </summary>
        public void UpdateFigureMenu()
        {
            Console.Clear();
            Console.WriteLine("Выберите фигурку для изменения");
            ConsoleMenu.ShowAllFigure(logic, logic.GetData().ReadGroupList()[0]);
            int num = validate.FigureIndexValid();
            Figure oldFigure = logic.ReadFigures().Find(i => i.Id == num);
            Figure figure = new Figure(oldFigure.Name, oldFigure.Universe, oldFigure.Series, oldFigure.Character, oldFigure.Price) { Id = num};
            bool flag = true;
            while (flag)
            {
                ConsoleMenu.UpdateMenu(figure);
                Console.Write("Ваш выбор: ");
                string ans = Console.ReadLine();
                switch (ans)
                {
                    case "1":
                        figure.Name = validate.StringValid("Введите новое имя: ");
                        break;
                    case "2":
                        figure.Universe = logic.GetData().ReadUniverse()[validate.UniverseIndexValid()];
                        break;
                    case "3":
                        figure.Series = validate.StringValid("Введите новую серию: ");
                        break;
                    case "4":
                        figure.Character = validate.StringValid("Введите нового персонажа: ");
                        break;
                    case "0":
                        flag = false;
                        break;
                    default: break;
                }
                UpdateFigure(figure);
            }
        }
    }
}
