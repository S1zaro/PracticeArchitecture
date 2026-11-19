using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    public class Logic<T> : ILogic<T> where T : class
    {

        public event Action<IEnumerable<T>> DataChanged;

        private static Random rnd = new Random();
        private IRepository<Figure> Repository { get; set; }

        private IBusinessLogic BusinessLogic { get; set; }

        private FigureLogicData Data { get; set; }
        public Logic(IRepository<Figure> repository, IBusinessLogic businessLogic, FigureLogicData data)
        {
            Repository = repository;
            BusinessLogic = businessLogic;
            Data = data;
        }

        


        
        public FigureLogicData GetData()
        {
            return Data;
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
            return BusinessLogic.GroupFigureBusiness(groupValue);
        }

        
        public Dictionary<string, decimal> SumCollectionFigure()
        {
            return BusinessLogic.SumCollectionFigureBusiness();
        }

        public bool UpgradeFigure(int id, decimal coef)
        {
            return BusinessLogic.UpgradeFigureBusiness(id, coef, (decimal)rnd.NextDouble() <= Data.CalcChance(coef));
        }

        
    }
}
