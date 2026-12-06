using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IView
    {
        /// <summary>
        /// Метод перерисовки главного окна
        /// </summary>
        /// <param name="info">DTO-контейнер с списокм обхектов, их суммой и значениями группировки</param>
        void RedrawForm(DataDTO info);

        /// <summary>
        /// Событие открытия окна добавления
        /// </summary>
        event Action<EntityEventArgs> AddButtonEvent;

        /// <summary>
        /// Событие удаление объекта
        /// </summary>
        event Action<EntityEventArgs> DeleteDataEvent;

        /// <summary>
        /// Событие открытия окна обновления
        /// </summary>
        event Action<EntityEventArgs> UpdateButtonEvent;

        /// <summary>
        /// Событие открытия окна улучшения
        /// </summary>
        event Action<EntityEventArgs> UpgradeButtonEvent;


        /// <summary>
        /// Событие изменения значения группировки
        /// </summary>
        event Action<EntityEventArgs> FilterSelectedEvent;

        /// <summary>
        /// Метод выводящий текущее значение группировки
        /// </summary>
        /// <returns>значение группировки</returns>
        string GetGroupValue();

        /// <summary>
        /// Метод вывода ошибки
        /// </summary>
        /// <param name="message">сообщение ошибки</param>
        void ShowError(string message);


        /// <summary>
        /// Метод создания окна добавления
        /// </summary>
        /// <param name="data">DTO-контейнер с списком вселенных</param>
        /// <returns>экземпляр окна</returns>
        IAddView OpenAddView(DataDTO data);

        /// <summary>
        /// Метод создания окна обновления
        /// </summary>
        /// <param name="data">DTO-контейнер c объектом обновления и списком вселенных</param>
        /// <returns>экземпляр окна</returns>
        IUpdateView OpenUpdateView(DataDTO data);

        /// <summary>
        /// Метод создания окна улучшения
        /// </summary>
        /// <param name="data">DTO-контейнер с списоком объектов</param>
        /// <returns>экземпляр окна</returns>
        IUpgradeView OpenUpgradeView(DataDTO data);
    }
}
