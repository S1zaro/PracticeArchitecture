using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class EntityEventArgs : EventArgs
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Universe { get; set; }
        public string Series { get; set; }
        public string Character { get; set; }

        public decimal Price { get; set; }

        public string[] list { get; set;  }
        public string[] UniverseList { get; set; }
        public decimal Coef { get; set; }
        public string groupText {  get; set; }

        public Dictionary<string, List<FigureDTO>> ListFigure { get; set; }

        public Dictionary<string, decimal> SumCollect { get; set; }

        /// <summary>
        /// Конструкто для передачи добавленой фигурки
        /// </summary>
        /// <param name="name"></param>
        /// <param name="universe"></param>
        /// <param name="series"></param>
        /// <param name="character"></param>
        public EntityEventArgs(string name, string universe, string series, string character)
        {
            Name = name;
            Universe = universe;
            Series = series;
            Character = character;
        }


        /// <summary>
        /// Конструктор для октрытия окна улучшения
        /// </summary>
        /// <param name="list">Списко фигурок</param>
        public EntityEventArgs(Dictionary<string, List<FigureDTO>> list)
        {
            ListFigure = list;
        }

        /// <summary>
        /// Конструктор для окна добавление фигурки
        /// </summary>
        /// <param name="list">Список вселенных</param>
        public EntityEventArgs(string[] list)
        {
            this.list = list;
        }

        /// <summary>
        /// Конструктор для открытия главного окна
        /// </summary>
        /// <param name="list">список группировки</param>
        /// <param name="groupList">список фигурок</param>
        /// <param name="sumCollect">сумма коллекции</param>
        public EntityEventArgs(string[] list, Dictionary<string, List<FigureDTO>> groupList, Dictionary<string, decimal> sumCollect, string[] universeList)
        {
            ListFigure = groupList;
            this.list = list;
            SumCollect = sumCollect;
            UniverseList = universeList;
        }

        /// <summary>
        /// Конструктор для передачи фигурки на улучшения
        /// </summary>
        /// <param name="id">id фигурки</param>
        /// <param name="coef">коэффицент улучшения</param>
        public EntityEventArgs(int id, decimal coef)
        {
            Id = id;
            Coef = coef;
        }

        /// <summary>
        /// Конструктор для открытия окна обновления фигурки
        /// </summary>
        /// <param name="id">id объекта</param>
        /// <param name="name">Название объекта</param>
        /// <param name="universe">Вселенная объекта</param>
        /// <param name="series">Серия объекта</param>
        /// <param name="character">Персонаж объекта</param>
        /// <param name="price">Цена объект</param>
        /// <param name="list">список вселенных</param>
        public EntityEventArgs(int id, string name, string universe, string series, string character, decimal price, string[] list)
        {
            Id = id;
            Name = name;
            Universe = universe;
            Series = series;
            Character = character;
            Price = price;
            this.list = list;
        }

        /// <summary>
        /// Конструктор для передачи обновленной фигурки
        /// </summary>
        /// <param name="id">id объекта</param>
        /// <param name="name">Название объекта</param>
        /// <param name="universe">Вселенная объекта</param>
        /// <param name="series">Серия объекта</param>
        /// <param name="character">Персонаж объекта</param>
        /// <param name="price">Цена объект</param>
        public EntityEventArgs(int id, string name, string universe, string series, string character, decimal price)
        {
            Id = id;
            Name = name;
            Universe = universe;
            Series = series;
            Character = character;
            Price = price;
        }
        

        /// <summary>
        /// Конструктор для выбора объекта на удаление/изменение
        /// </summary>
        /// <param name="id">Id объекта</param>
        public EntityEventArgs(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Конструктор для группировки
        /// </summary>
        /// <param name="text">значение группировки</param>
        public EntityEventArgs(string text)
        {
            groupText = text;
        }
    }
}
