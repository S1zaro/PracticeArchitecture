using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    public class Logic : ILogic
    {
        private static Random rnd = new Random();
        private IRepository<Figure> Repository { get; set; }

        private IBusinessLogic BusinessLogic { get; set; }
        public Logic(IRepository<Figure> repository, IBusinessLogic businessLogic)
        {
            Repository = repository;
            BusinessLogic = businessLogic;
        }

        private FigureLogicData data = new FigureLogicData();


        
        public FigureLogicData GetData()
        {
            return data;
        }

        
        public List<Figure> ReadFigures()
        {
            return Repository.ReadAll().ToList();
            
        }
        

        
        public void FigureAdd(string name, string universe, string series, string character)
        {
            decimal price = rnd.Next(1, 1001);
            List<Figure> Figures = Repository.ReadAll().ToList();
            if (Figures.All(figure => figure.Name != name))
            {
                Figure obj = new Figure(name, universe, series, character, price);
                Repository.Create(obj);


            }
            else { throw new ArgumentException(); }



        }


        public void FigureRemove(int number)
        {
            Figure figureToRemove = Repository.ReadById(number);
            if (figureToRemove != null) {
                Repository.Delete(figureToRemove);
            }
            else
            {
                throw new ArgumentException();
            }

            
        }

       
        public void FigureUpdate(int Id, string newName, string newUniverse, string newSeries, string newCharacter, decimal newPrice)
        {
            Figure OldFigure = Repository.ReadById(Id);
            if (Repository.ReadAll().ToList().Any(figure => figure.Name == newName && OldFigure.Name != newName))
            {
                throw new ArgumentException();
            }
            OldFigure.Name = newName;
            OldFigure.Universe = newUniverse;
            OldFigure.Price = newPrice;
            OldFigure.Series = newSeries;
            OldFigure.Character = newCharacter;
            Repository.Update(OldFigure);
        }


        
        public Dictionary<string,List<Figure>> GroupFigure(string groupValue)
        {
            return BusinessLogic.GroupFigure(groupValue);
        }

        
        public Dictionary<string, decimal> SumCollectionFigure()
        {
            return BusinessLogic.SumCollectionFigure(data);
        }

        public bool UpgradeFigure(int id, decimal coef)
        {
            return BusinessLogic.UpgradeFigure(id, coef, (decimal)rnd.NextDouble() <= data.CalcChance(coef));
        }

        
    }
}
