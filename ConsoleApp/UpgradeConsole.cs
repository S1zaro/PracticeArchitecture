using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ConsoleApp
{
    public class UpgradeConsole : IUpgradeView
    {
        public DataDTO Data;
        public UpgradeConsole(DataDTO data)
        {
            Data = data;
        }

        public event Action<EntityEventArgs> UpgradeButtonClick;

        public event Func<decimal, decimal> ChangeBarEvent;

        public void ShowError(string message)
        {
            Console.WriteLine(message);
            Thread.Sleep(1000);
        }
        public void CloseView()
        {
            Console.Clear();
        }

        

        public void OpenView()
        {
            Console.Clear();
            Console.WriteLine("Выберите фигурку для улучшения");
            ConsoleMenu.ShowAllFigure(Data, "");
            int num = ConsoleValidate.FigureIndexValid(Data);
            FigureDTO figure = null;
            foreach (var item in Data.GroupList.Values)
            {
                figure = item.Find(i => i.Id == num);
                if (figure != null)
                {
                    break;
                }
            }
            UpgradeViewMenu(figure);

        }

        /// <summary>
        /// Метод выбора коэффицента улучшения и запуска самого улучшения
        /// </summary>
        /// <param name="figure">объект улучшения</param>
        public void UpgradeViewMenu(FigureDTO figure)
        {
            decimal coef = 1.5m;
            ConsoleKey key = ConsoleKey.A;
            while (key != ConsoleKey.Enter)
            {

                decimal chance = ChangeBarEvent.Invoke(coef);
                Console.Clear();
                Console.WriteLine("[W] - увеличить");
                Console.WriteLine("[S] - уменьшить");
                Console.WriteLine("Enter - потдвердить");
                Console.WriteLine($"Множитель - {coef}x");
                Console.WriteLine($"Шанс - {((int)chance)}%");
                Console.WriteLine($"Цена фигурки: {figure.Price} -> {figure.Price * coef}");
                switch (key)
                {
                    case ConsoleKey.S:
                        coef -= 0.1m;
                        if (coef <= 1.4m)
                        {
                            coef = 2.5m;
                        }
                        break;
                    case ConsoleKey.W:
                        coef += 0.1m;
                        if (coef >= 2.6m)
                        {
                            coef = 1.5m;
                        }
                        break;
                    default:
                        break;
                }

                key = Console.ReadKey(true).Key;
            }
            EntityEventArgs args = new EntityEventArgs(figure.Id, coef);
            UpgradeButtonClick?.Invoke(args);
        }

    }
}
