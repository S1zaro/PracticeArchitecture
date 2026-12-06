using Ninject;
using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace ConsoleApp
{
    public class Program : Shared.IView
    {

        public DataDTO Data;

        private string GroupValue { get; set; }
        public Program(DataDTO data)
        {
            Data = data;
            GroupValue = Data.ListData[0];
        }


        /// <summary>
        /// Метод проверяющий наличие фигурок
        /// </summary>
        /// <returns>true-есть хотя бы 1 фигурка, false-фигурок нет</returns>
        private bool CheckCountFigures()
        {
            if (Data.GroupList.Values.Count == 0)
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

        public event Action<EntityEventArgs> AddButtonEvent;

        public event Action<EntityEventArgs> DeleteDataEvent;

        public event Action<EntityEventArgs> UpdateButtonEvent;

        public event Action<EntityEventArgs> UpgradeButtonEvent;

        public event Action<EntityEventArgs> FilterSelectedEvent;


        public string GetGroupValue()
        {
            switch (GroupValue)
            {
                case "Серия":
                    return "Серия";
                case "Персонаж":
                    return "Персонаж";
                case "":
                    return "";
                default: return "";

            }
        }
        public void ShowError(string message)
        {
            Console.WriteLine(message);
        }

        public void AddButtonClick()
        {
            EntityEventArgs args = new EntityEventArgs(Data.UniverseList);
            AddButtonEvent?.Invoke(args);
        }

        public void UpdateButtonClick()
        {
            int id = ConsoleMenu.UpdateFigureMenu(Data);
            FigureDTO figure = null;
            foreach (var i in Data.GroupList.Values)
            {
                figure = i.Find(k => k.Id == id);
                if (figure != null)
                {
                    break;
                }
            }
            EntityEventArgs args = new EntityEventArgs(figure.Id, figure.Name, figure.Universe, figure.Series, figure.Character, figure.Price, Data.UniverseList);
            UpdateButtonEvent?.Invoke(args);
        }

        public void DeleteButtonClick()
        {
            EntityEventArgs id = new EntityEventArgs(ConsoleMenu.DeleteFigureMenu(Data));
            DeleteDataEvent?.Invoke(id);

        }

        public void UpgradeButtonClick()
        {
            EntityEventArgs args = new EntityEventArgs(Data.GroupList);
            UpgradeButtonEvent?.Invoke(args);
        }
        

        public IAddView OpenAddView(DataDTO data)
        {
            AddConsole form = new AddConsole(data);
            return form;
        }
        public IUpdateView OpenUpdateView(DataDTO data)
        {
            UpdateConsole form = new UpdateConsole(data);
            return form;
        }

        public IUpgradeView OpenUpgradeView(DataDTO data)
        {
            UpgradeConsole form = new UpgradeConsole(data);
            return form;
        }

        public void RedrawForm(DataDTO data)
        {
            Data = data;
            
        }


        /// <summary>
        /// Главный цикл приложения
        /// </summary>
        public void Game()
        {
            RedrawForm(Data);
            bool exit = false;
            while (!exit)
            {
                string[] groupList = Data.ListData;
                ConsoleMenu.Menu(Data, GroupValue);
                string answer = Console.ReadLine().ToLower();
                switch (answer)
                {
                    case "1":
                        AddButtonClick();
                        break;
                    case "2":
                        if (CheckCountFigures())
                        {
                            UpdateButtonClick();
                        }
                        break;
                    case "3":
                        if (CheckCountFigures())
                        {
                            DeleteButtonClick();
                        }
                        break;
                    case "4":
                        ConsoleMenu.SumCollectMenu(Data);
                        ConsoleKey key = Console.ReadKey(true).Key;
                        if (key == ConsoleKey.Escape)
                        {
                            RedrawForm(Data);
                        }
                        break;
                    case "5":
                        if (CheckCountFigures())
                        {
                            UpgradeButtonClick();
                        }
                        break;
                    case "q":
                        Console.Clear();
                        GroupValue = groupList[1];
                        EntityEventArgs args = new EntityEventArgs(GroupValue);
                        FilterSelectedEvent?.Invoke(args);
                        break;
                    case "w":
                        Console.Clear();
                        GroupValue = groupList[2];
                        args = new EntityEventArgs(GroupValue);
                        FilterSelectedEvent?.Invoke(args);
                        break;
                    case "e":
                        Console.Clear();
                        GroupValue = groupList[0];
                        args = new EntityEventArgs(GroupValue);
                        FilterSelectedEvent?.Invoke(args);
                        break;
                    case "0":
                        exit = true;
                        break;
                }
            }
        }
        static void Main(string[] args)
        {
            
            
        }
    }
}
