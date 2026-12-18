using BusinessLogic;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ninject;
using Shared;
using WindowsForms;
using ConsoleApp;

namespace Presenter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ILogic<Figure> logic = ninjectKernel.Get<ILogic<Figure>>();

            Dictionary<string, List<Figure>> groupList = logic.GroupFigure("");

            Dictionary<string, List<FigureDTO>> listDTO = new Dictionary<string, List<FigureDTO>>();

            foreach (var i in groupList)
            {
                List<FigureDTO> figures = new List<FigureDTO>();
                foreach (var f in i.Value)
                {
                    figures.Add(new FigureDTO(f.Id, f.Name, f.Universe, f.Series, f.Character, f.Price, ""));

                }
                listDTO.Add(i.Key, figures);
            }
            Dictionary<string, decimal> sumCollect = logic.SumCollectionFigure();

            string[] grouplist = logic.GetData().ReadGroupList();

            DataDTO data = new DataDTO(grouplist, listDTO, sumCollect, logic.GetData().ReadUniverse());

            Console.WriteLine("1. WindowsForms");
            Console.WriteLine("2. ConsoleApp");
            string choice = Console.ReadLine();
            bool flag = true;
            while (flag)
            {
                switch (choice)
                {
                    case "1":
                        flag = false;
                        var view = new MainForm(data);
                        FigurePresenter presenter = new FigurePresenter(view, logic);
                        Application.Run(view);
                        break;
                    case "2":
                        flag = false;
                        Console.Clear();
                        var _view = new ConsoleApp.Program(data);
                        presenter = new FigurePresenter(_view, logic);
                        _view.Game();
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("1. WindowsForms");
                        Console.WriteLine("2. ConsoleApp");
                        choice = Console.ReadLine();
                        break;
                }
            }
            
        }
    }
}
