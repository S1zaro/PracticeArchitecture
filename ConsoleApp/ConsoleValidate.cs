using Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ConsoleApp
{
    public static class ConsoleValidate
    {
        

        /// <summary>
        /// Валидация текстового поля
        /// </summary>
        /// <param name="str">строчка запроса</param>
        /// <returns>допустимый текст</returns>
        public static string StringValid(string str)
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
        /// <param name="data">DTO-контейнер с списокм вселенных</param>
        /// <returns>допустимый индекс</returns>
        public static int UniverseIndexValid(DataDTO data)
        {
            Console.WriteLine("Выберите вселенную:");
            for (int i = 0; i < data.UniverseList.Length; i++)
            {
                Console.WriteLine($"[{i}] {data.UniverseList[i]}");
            }
            Console.Write("Ваш выбор: ");
            string value = Console.ReadLine();
            while (!int.TryParse(value, out int num) || num < 0 || num >= data.UniverseList.Length)
            {
                Console.Write("Неккоректное значение, повторите: ");
                value = Console.ReadLine();
            }
            return int.Parse(value);
        }


        /// <summary>
        /// Валидация индекса из списка фигурок
        /// </summary>
        /// <param name="data">DTO-контейнер с списокм объектов</param>
        /// <returns>Допустимый индекс</returns>
        public static int FigureIndexValid(DataDTO data)
        {
            Console.Write("Ваш выбор: ");
            string value = Console.ReadLine();
            bool flag = false;
            while (!int.TryParse(value, out int num) || !flag)
            {
                foreach (var i in data.GroupList.Values)
                {
                    if (i.Find(k => k.Id == num) != null)
                    {
                        flag = true;
                    }
                }
                if (flag == false)
                {
                    Console.Write("Неккоректное значение, повторите: ");
                    value = Console.ReadLine();
                }

            }
            return int.Parse(value);
        }


    }
}
