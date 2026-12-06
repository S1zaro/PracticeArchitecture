using Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        /// Метод выводящий список всех фигурко
        /// </summary>
        /// <param name="data">DTO-контейнер с списком объектов</param>
        /// <param name="groupText">значение группировки</param>
        public static void ShowAllFigure(DataDTO data, string groupText)
        {

            Dictionary<string, List<FigureDTO>> list = data.GroupList;
            foreach (var k in list)
            {
                if (groupText != "")
                {
                    Console.WriteLine($"========================{k.Key}=========================");
                }
                foreach (var v in k.Value)
                {
                    Console.WriteLine($"({v.Id}) Название: {v.Name}, Вселенная: {v.Universe}, Серия: {v.Series}, Персонаж: {v.Character}, Цена: {v.Price}");
                }
            }
        }


        /// <summary>
        /// Метод выводящий меню приложения
        /// </summary>
        /// <param name="data">DTO-контейнер с списком фигурок</param>
        /// <param name="groupText">значение группировки</param>
        public static void Menu(DataDTO data, string groupText)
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
            ShowAllFigure(data,groupText);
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
        /// <param name="entity">экземпляр объекта на обновление</param>
        public static void UpdateMenu(FigureDTO entity)
        {
            Console.Clear();
            Console.WriteLine($"Ваша фигурка - Название - {entity.Name}, Вселенная - {entity.Universe}, Серия - {entity.Series}, Персонаж - {entity.Character}, Цена - {entity.Price}");
            Console.WriteLine("Что вы хотите изменить?");
            Console.WriteLine("[1]Название");
            Console.WriteLine("[2]Вселенная");
            Console.WriteLine("[3]Серия");
            Console.WriteLine("[4]Персонаж");
        }



        
        /// <summary>
        /// Метод выводящий меню стоимости коллекции
        /// </summary>
        /// <param name="data">DTO-контейнер с словарем содержащий стоимость коллекции</param>
        public static void SumCollectMenu(DataDTO data)
        {
            Console.Clear();
            Console.WriteLine($"Общая стоимость вашей коллекции - {data.SumCollect.Sum(i => i.Value)}$");

            foreach (var univ in data.SumCollect)
            {
                Console.WriteLine($"Общая стоимость {univ.Key}-фигурок - {univ.Value}$");

            }
            Console.WriteLine("[Esc]Выход");
        }


        /// <summary>
        /// Метод выводящий меню выбора объекта на обновление
        /// </summary>
        /// <param name="data">DTO-контейнер с списком объектов</param>
        /// <returns>id объекта</returns>
        public static int UpdateFigureMenu(DataDTO data)
        {
            Console.Clear();
            Console.WriteLine("Выберите фигурку для изменения");
            ShowAllFigure(data,"");
            return ConsoleValidate.FigureIndexValid(data);
        }


        /// <summary>
        /// Метод выводящий меню выбора объекта на удаление
        /// </summary>
        /// <param name="data">DTO-контейнер с списком объектов</param>
        /// <returns>id объекта</returns>
        public static int DeleteFigureMenu(DataDTO data)
        {
            Console.Clear();
            Console.WriteLine("Выберите Id фигурки на удаление:");
            ShowAllFigure(data, "");
            return ConsoleValidate.FigureIndexValid(data);

        }

    }
}
