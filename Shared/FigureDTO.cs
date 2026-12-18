using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class FigureDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public int Id { get; set; }
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
        private string _name;
        public string Universe
        {
            get
            {
                return _universe;
            }
            set
            {
                _universe = value;
                OnPropertyChanged(nameof(Universe));
            }
        }
        private string _universe;
        public  string Series
        {
            get
            {
                return _series;
            }
            set
            {
                _series = value;
                OnPropertyChanged(nameof(Series));
            }
        }

        private string _series;
        public  string Character
        {
            get
            {
                return _character;
            }
            set
            {
                _character = value;
                OnPropertyChanged(nameof(Character));
            }
        }
        private string _character;
        public decimal Price
        {
            get
            {
                return _price;
            }
            set
            {
                _price = value;
                if (_price < 0)
                {
                    _price = 0;
                }
                OnPropertyChanged(nameof(Price));
            }
        }
        private decimal _price;

        public string GroupName
        {
            get
            {
                return _groupName;
            }
            set
            {
                _groupName = value;
            }
        }
        private string _groupName;

        /// <summary>
        /// Конструктор создающий объект для передачи между окнами
        /// </summary>
        /// <param name="id">ID объекта</param>
        /// <param name="name">Название объекта</param>
        /// <param name="universe">Вселенная объекта</param>
        /// <param name="series">Серия объекта</param>
        /// <param name="character">Персонаж объекта</param>
        /// <param name="price">Цена объекта</param>
        public FigureDTO(int id, string name, string universe, string series, string character, decimal price, string groupName)
        {
            Id = id;
            Name = name;
            Universe = universe;
            Series = series;
            Character = character;
            Price = price;
            GroupName = groupName;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
       
    }
}
