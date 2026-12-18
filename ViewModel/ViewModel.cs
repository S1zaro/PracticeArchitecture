using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class ViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Метод инициализирующие начальные данные в View
        /// </summary>
        public virtual void Start()
        {

        }

        /// <summary>
        /// событие закрытия окна
        /// </summary>
        public Action<ViewModel> CloseWindow;
    }
}
