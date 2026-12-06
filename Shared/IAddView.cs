using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IAddView
    {
        /// <summary>
        /// Событие создания нового объекта
        /// </summary>
        event Action<EntityEventArgs> AddButtonClick;

        /// <summary>
        /// Метод вывода ошибки
        /// </summary>
        /// <param name="message">сообщение ошибки</param>
        void ShowError(string message);

        /// <summary>
        /// Метод закрытия окна
        /// </summary>
        void CloseView();

        /// <summary>
        /// Метод открытия окна
        /// </summary>
        void OpenView();
    }
}
