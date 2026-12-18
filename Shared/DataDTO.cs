using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class DataDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public FigureDTO Figure { get; set; }
        public string[] ListData { get; set; }
        public string[] UniverseList { get; set; }

        public Dictionary<string, decimal> SumCollect
        {
            get
            {
                return _sumCollect;
            }
            set
            {
                _sumCollect = value;
                OnPropertyChanged(nameof(SumCollect));
            }
        }
        private Dictionary<string, decimal> _sumCollect;
        public Dictionary<string, List<FigureDTO>> GroupList
        {
            get
            {
                return _groupList;
            }
            set
            {
                _groupList = value;
                OnPropertyChanged(nameof(GroupList));
            }
        }
        private Dictionary<string, List<FigureDTO>> _groupList;

        /// <summary>
        /// Конструктор для главного окна
        /// </summary>
        /// <param name="list">Список доступной группировки</param>
        /// <param name="groupList">Сгруппировный список сущностей</param>
        /// <param name="sumCollect">Общая сумма коллекции сущностей</param>
        public DataDTO(string[] list, Dictionary<string, List<FigureDTO>> groupList, Dictionary<string, decimal> sumCollect, string[] universeList)
        {
            GroupList = groupList;
            ListData = list;
            SumCollect = sumCollect;
            UniverseList = universeList;
        }

        /// <summary>
        /// Конструктор для окна добавления
        /// </summary>
        /// <param name="list">список вселенных</param>
        public DataDTO(string[] list)
        {
            UniverseList = list;
        }

        /// <summary>
        /// Конструктор для окна обновления объекта
        /// </summary>
        /// <param name="figure">выбранный объект</param>
        /// <param name="listData">список вселенных</param>
        public DataDTO(FigureDTO figure, string[] listData)
        {
            Figure = figure;
            UniverseList = listData;
        }

        /// <summary>
        /// Конструктор для окна улучшения объекта
        /// </summary>
        /// <param name="groupList"></param>
        public DataDTO(Dictionary<string,List<FigureDTO>> groupList)
        {
            GroupList = groupList;
        }
    }
}
