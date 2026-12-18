using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Web.UI.WebControls;

namespace ConsoleApp
{
    public class UpdateConsole : IUpdateView
    {
        public DataDTO Data;
        public UpdateConsole(DataDTO data)
        {
            Data = data;
        }

        public event Action<EntityEventArgs> UpdateButtonClick;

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
            FigureDTO figure = new FigureDTO(Data.Figure.Id, Data.Figure.Name, Data.Figure.Universe, Data.Figure.Series, Data.Figure.Character, Data.Figure.Price,"");
            ConsoleMenu.UpdateMenu(figure);
            Console.Write("Ваш выбор: ");
            string ans = Console.ReadLine();
            switch (ans)
            {
                case "1":
                    figure.Name = ConsoleValidate.StringValid("Введите новое имя: ");
                    break;
                case "2":
                    figure.Universe = Data.UniverseList[ConsoleValidate.UniverseIndexValid(Data)];
                    break;
                case "3":
                    figure.Series = ConsoleValidate.StringValid("Введите новую серию: ");
                    break;
                case "4":
                    figure.Character = ConsoleValidate.StringValid("Введите нового персонажа: ");
                    break;
                default:
                    ShowError("Неккоректный ввод");
                    break;
            }
            EntityEventArgs args = new EntityEventArgs(figure.Id, figure.Name, figure.Universe, figure.Series, figure.Character, figure.Price, Data.ListData);
            UpdateButtonClick?.Invoke(args);
        }

    }
}
