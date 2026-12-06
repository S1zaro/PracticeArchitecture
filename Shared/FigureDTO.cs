using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class FigureDTO
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Universe { get; set; }
        public string Series { get; set; }
        public string Character { get; set; }
        public decimal Price { get; set; }

        

        /// <summary>
        /// Конструктор создающий объект для передачи между окнами
        /// </summary>
        /// <param name="id">ID объекта</param>
        /// <param name="name">Название объекта</param>
        /// <param name="universe">Вселенная объекта</param>
        /// <param name="series">Серия объекта</param>
        /// <param name="character">Персонаж объекта</param>
        /// <param name="price">Цена объекта</param>
        public FigureDTO(int id, string name, string universe, string series, string character, decimal price)
        {
            Id = id;
            Name = name;
            Universe = universe;
            Series = series;
            Character = character;
            Price = price;
        }

       
    }
}
