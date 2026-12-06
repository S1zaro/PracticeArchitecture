using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class AddConsole : IAddView
    {
        DataDTO Data;
        public event Action<EntityEventArgs> AddButtonClick;
        public AddConsole(DataDTO data)
        {
            Data = data;
        }

        public void ShowError(string message)
        {
            Console.WriteLine(message);
            Thread.Sleep(1000);
            OpenView();
        }
        public void CloseView()
        {
            Console.Clear();
        }
        

        public void OpenView()
        {
            Console.Clear();
            Console.WriteLine("Создание новой фигурки:");

            string name = ConsoleValidate.StringValid("Впишите название фигурки:");

            string universe = Data.UniverseList[ConsoleValidate.UniverseIndexValid(Data)];

            string series = ConsoleValidate.StringValid("Впишите серию фигурки:");

            string character = ConsoleValidate.StringValid("Впишите персонажа фигурки:");

            EntityEventArgs figure = new EntityEventArgs(name, universe, series, character);
            AddButtonClick?.Invoke(figure);
        }

    }
}
