using BusinessLogic;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class AddConsole
    {
        private ILogic logic;
        private ConsoleValidate validate;
        public AddConsole(ILogic logic, ConsoleValidate validate )
        {
            this.logic = logic;
            this.validate = validate;
        }

        /// <summary>
        /// Метод добавляющий фигурку
        /// </summary>
        /// <param name="figure">фигурка на добавление</param>
        public void AddFigure(Figure figure)
        {
            while (true)
            {
                try
                {
                    logic.FigureAdd(figure.Name, figure.Universe, figure.Series, figure.Character);
                    return;
                }
                catch (ArgumentException)
                {
                    figure.Name = validate.StringValid("Имя занято, повторите: ");
                }

            }
        }

        /// <summary>
        /// Метод ввода данных фигурки на добавление
        /// </summary>
        public void AddFigureMenu()
        {
            Console.Clear();
            Console.WriteLine("Создание новой фигурки:");

            string name = validate.StringValid("Впишите название фигурки:");

            string universe = logic.GetData().ReadUniverse()[validate.UniverseIndexValid()];

            string series = validate.StringValid("Впишите серию фигурки:");

            string character = validate.StringValid("Впишите персонажа фигурки:");

            AddFigure(new Figure(name, universe, series, character, 0));
        }

    }
}
