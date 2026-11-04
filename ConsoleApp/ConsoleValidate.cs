using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ConsoleApp
{
    public class ConsoleValidate
    {
        private ILogic logic;
        public ConsoleValidate(ILogic logic)
        {
            this.logic = logic;
        }

        /// <summary>
        /// Валидация текстового поля
        /// </summary>
        /// <param name="str">строчка запроса</param>
        /// <returns>допустимый текст</returns>
        public string StringValid(string str)
        {
            string value = "";
            Console.Write(str);
            value = Console.ReadLine();
            while (String.IsNullOrWhiteSpace(value) || int.TryParse(value, out int num))
            {
                Console.Write("Значение введено неправильно, повторите: ");
                value = Console.ReadLine();

            }
            return value;
        }

        /// <summary>
        /// Валидация выбраанного индекса вселенной фигурки
        /// </summary>
        /// <returns>допустимый индекс</returns>
        public int UniverseIndexValid()
        {
            Console.WriteLine("Выберите вселенную:");
            for (int i = 0; i < logic.GetData().ReadUniverse().Length; i++)
            {
                Console.WriteLine($"[{i}] {logic.GetData().ReadUniverse()[i]}");
            }
            Console.Write("Ваш выбор: ");
            string value = Console.ReadLine();
            while (!int.TryParse(value, out int num) || num < 0 || num >= logic.GetData().ReadUniverse().Length)
            {
                Console.Write("Неккоректное значение, повторите: ");
                value = Console.ReadLine();
            }
            return int.Parse(value);
        }

        /// <summary>
        /// Валидация индекса из списка фигурок
        /// </summary>
        /// <returns>допустимый индекс фигурки</returns>
        public int FigureIndexValid()
        {
            Console.Write("Ваш выбор: ");
            string value = Console.ReadLine();
            while (!int.TryParse(value, out int num) || logic.ReadFigures().Find(i => i.Id == num) == null)
            {
                Console.Write("Неккоректное значение, повторите: ");
                value = Console.ReadLine();

            }
            return int.Parse(value);
        }


    }
}
