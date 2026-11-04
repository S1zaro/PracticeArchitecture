using BusinessLogic;
using Model;
using Ninject;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp
{
    public class Program
    {
        /// <summary>
        /// Метод проверяющий наличие хотя бы одной фигурки
        /// </summary>
        /// <param name="logic">экземпляр логики</param>
        /// <returns>true-есть хотя бы 1 фигурка, false-фигурок нет</returns>
        private static bool CheckCountFigures(ILogic logic)
        {
            if (logic.ReadFigures().Count == 0)
            {
                Console.Clear();
                Console.WriteLine("У вас нет фигурок");
                Thread.Sleep(2000);
                return false;
            }
            else
            {
                return true;
            }
        }
        
        static void Main(string[] args)
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = ninjectKernel.Get<ILogic>();


            ConsoleValidate validate = new ConsoleValidate(logic);

            AddConsole add = new AddConsole(logic, validate);
            DeleteConsole delete = new DeleteConsole(logic, validate);
            SumCollectionConsole sumCollect = new SumCollectionConsole(logic);
            UpdateConsole update = new UpdateConsole(logic, validate);
            UpgradeConsole upgrade = new UpgradeConsole(logic, validate);

            bool exit = false;
            string[] groupList = logic.GetData().ReadGroupList();
            string groupValue = groupList[0];
            while (!exit)
            {
                
                ConsoleMenu.Menu(logic, groupValue);
                string answer = Console.ReadLine().ToLower();
                switch (answer)
                {
                    case "1":
                        add.AddFigureMenu();
                        break;
                    case "2":
                        if (CheckCountFigures(logic))
                        {
                            update.UpdateFigureMenu();
                        }
                        break;
                    case "3":
                        if (CheckCountFigures(logic))
                        {
                            delete.DeleteFigureMenu();
                        }
                        break;
                    case "4":
                        sumCollect.AllSumCollectionMenu();
                        break;
                    case "5":
                        if (CheckCountFigures(logic))
                        {
                            upgrade.UpgradeFigureMenu();
                        }
                        break;
                    case "q":
                        groupValue = groupList[1];
                        break;
                    case "w":
                        groupValue = groupList[2];
                        break;
                    case "e":
                        groupValue = groupList[0];
                        break;
                    case "0":
                        exit = true;
                        break;
                }
            }
        }
    }
}
