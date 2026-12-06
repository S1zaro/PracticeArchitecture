using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IUpdateView
    {
        /// <summary>
        /// Событие обновления объекта
        /// </summary>
        event Action<EntityEventArgs> UpdateButtonClick;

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
