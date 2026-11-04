using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class DeleteConsole
    {
        private ILogic logic;
        private ConsoleValidate validate;
        public DeleteConsole(ILogic logic, ConsoleValidate validate)
        {
            this.logic = logic;
            this.validate = validate;
        }

        /// <summary>
        /// Метод удаления фигурки
        /// </summary>
        public void DeleteFigureMenu()
        {
            Console.Clear();
            Console.WriteLine("Выберите Id фигурки на удаление:");
            ConsoleMenu.ShowAllFigure(logic, logic.GetData().ReadGroupList()[0]);
            int num = validate.FigureIndexValid();

            while (true)
            {
                try
                {
                    logic.FigureRemove(num);
                    return;
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Фигурки с данным Id не существует");
                    num = validate.FigureIndexValid();
                }

            }
        }
    }
}
