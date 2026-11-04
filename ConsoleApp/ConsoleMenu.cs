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
    public static class ConsoleMenu
    {
        
        /// <summary>
        /// Метод выводящий список фигурок в консоль
        /// </summary>
        /// <param name="logic">экземпляр логики</param>
        /// <param name="gropText">значение группировки</param>
        public static void ShowAllFigure(ILogic logic, string gropText)
        {
            if (gropText == "")
            {
                foreach (var figure in logic.ReadFigures())
                {
                    Console.WriteLine($"({figure.Id}) Название: {figure.Name}, Вселенная: {figure.Universe}, Серия: {figure.Series}, Персонаж: {figure.Character}, Цена: {figure.Price}");
                }
            }
            else
            {
                Dictionary<string, List<Figure>> list = logic.GroupFigure(gropText);
                foreach (var k in list)
                {
                    Console.WriteLine($"========================{k.Key}=========================");
                    foreach (var v in k.Value)
                    {
                        Console.WriteLine($"({v.Id}) Название: {v.Name}, Вселенная: {v.Universe}, Серия: {v.Series}, Персонаж: {v.Character}, Цена: {v.Price}");
                    }
                }
            }
        }


        /// <summary>
        /// Метод выводящий главное меню в консоль
        /// </summary>
        /// <param name="logic">экземпляр логики</param>
        /// <param name="groupText">параметр группировки фигурок</param>
        public static void Menu(ILogic logic, string groupText)
        {
            Console.Clear();
            Console.WriteLine("Приложение с коллекционными фигурками");
            Console.WriteLine("=====================================");
            Console.Write("Сгруппировать фигурки: ");
            if (groupText == "Серия")
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            Console.Write("[Q]по серии ");
            Console.ResetColor();
            if (groupText == "Персонаж")
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            Console.Write("[W]по персонажам ");
            Console.ResetColor();
            Console.WriteLine("[E]Сброс");
            Console.WriteLine("Ваши фигурки:");
            ShowAllFigure(logic, $"{groupText}");
            Console.WriteLine();
            Console.WriteLine("=====================================");
            Console.WriteLine("[1] Добавить фигурку");
            Console.WriteLine("[2] Изменить фигурку");
            Console.WriteLine("[3] Удалить фигурку");
            Console.WriteLine("[4] Стоимость вашей коллекции");
            Console.WriteLine("[5] Улучшить фигурку");
            Console.WriteLine("[0] Выйти");
            Console.Write("Ваш выбор: ");
        }


        /// <summary>
        /// Метод выводящий меню обновления фигурки
        /// </summary>
        /// <param name="figure">выбранная фигурка</param>
        public static void UpdateMenu(Figure figure)
        {
            Console.Clear();
            Console.WriteLine($"Ваша фигурка - Название - {figure.Name}, Вселенная - {figure.Universe}, Серия - {figure.Series}, Персонаж - {figure.Character}, Цена - {figure.Price}");
            Console.WriteLine("Что вы хотите изменить?");
            Console.WriteLine("[1]Название");
            Console.WriteLine("[2]Вселенная");
            Console.WriteLine("[3]Серия");
            Console.WriteLine("[4]Персонаж");
            Console.WriteLine("[0]Выход");
        }

        

        /// <summary>
        /// Метод выводящий меню улучшения фигурки
        /// </summary>
        /// <param name="logic">экземпляр логики</param>
        /// <param name="figure">выбранная фигурка</param>
        /// <param name="coef">коэффицент улучшения</param>
        public static void UpgradeMenu(ILogic logic, Figure figure, decimal coef)
        {
            decimal chance = logic.GetData().CalcChance(coef) * 100;
            Console.Clear();
            Console.WriteLine("[W] - увеличить");
            Console.WriteLine("[S] - уменьшить");
            Console.WriteLine("Enter - потдвердить");
            Console.WriteLine($"Множитель - {coef}x");
            Console.WriteLine($"Шанс - {((int)chance)}%");
            Console.WriteLine($"Цена фигурки: {figure.Price} -> {figure.Price * coef}");
        }

        /// <summary>
        /// Метод выводящий меню стоимости коллекции фигурок
        /// </summary>
        /// <param name="sumList">сгруппированый словарь по вселенным</param>
        public static void SumCollectMenu(Dictionary<string,decimal> sumList)
        {
            Console.Clear();
            Console.WriteLine($"Общая стоимость вашей коллекции - {sumList.Sum(i => i.Value)}$");

            foreach (var univ in sumList)
            {
                Console.WriteLine($"Общая стоимость {univ.Key}-фигурок - {univ.Value}$");

            }
            Console.WriteLine("[Esc]Выход");
        }

    }
}
