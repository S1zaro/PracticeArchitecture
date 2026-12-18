using DataAccessLayer;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace BusinessLogic
{
    public class Logic<T> : ILogic<T> where T : class
    {

        public event Action<EntityEventArgs> DataChanged;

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

        

        public Figure FindById(int id)
        {
            return Repository.ReadById(id);
        }
        
        public FigureLogicData GetData()
        {
            return Data;
        }

        
        public List<Figure> ReadFigures()
        {
            return Repository.ReadAll().ToList();
            
        }
        

        public Dictionary<string, List<FigureDTO>> GetDTO()
        {
            Dictionary<string, List<Figure>> groupList = GroupFigure("");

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

            return listDTO;
        }

        public void FigureAdd(Figure entity)
        {
            decimal price = rnd.Next(1, 1001);
            List<Figure> Figures = Repository.ReadAll().ToList();
            if (Figures.All(figure => figure.Name != entity.Name))
            {
                Figure obj = new Figure(0,entity.Name, entity.Universe, entity.Series, entity.Character, price);
                Repository.Create(obj);


                DataChanged?.Invoke(new EntityEventArgs(GetData().ReadGroupList(),GetDTO(),SumCollectionFigure(),GetData().ReadUniverse()));

            }
            else { throw new ArgumentException(); }



        }


        public void FigureRemove(int number)
        {
            Figure figureToRemove = Repository.ReadById(number);
            if (figureToRemove != null) {
                Repository.Delete(figureToRemove);
                DataChanged?.Invoke(new EntityEventArgs(GetData().ReadGroupList(), GetDTO(), SumCollectionFigure(), GetData().ReadUniverse()));
            }
            else
            {
                throw new ArgumentException();
            }

            
        }

       
        public void FigureUpdate(Figure figure)
        {
            Figure OldFigure = Repository.ReadById(figure.Id);
            if (Repository.ReadAll().ToList().Any(i => i.Name == figure.Name && OldFigure.Name != figure.Name))
            {
                throw new ArgumentException();
            }
            OldFigure.Name = figure.Name;
            OldFigure.Universe = figure.Universe;
            OldFigure.Price = figure.Price;
            OldFigure.Series = figure.Series;
            OldFigure.Character = figure.Character;
            Repository.Update(OldFigure);
            DataChanged?.Invoke(new EntityEventArgs(GetData().ReadGroupList(), GetDTO(), SumCollectionFigure(), GetData().ReadUniverse()));
        }


        
        public Dictionary<string,List<Figure>> GroupFigure(string groupValue)
        {
            Dictionary<string, List<Figure>> grouplist = BusinessLogic.GroupFigureBusiness(groupValue);

            Dictionary<string, List<FigureDTO>> listDTO = new Dictionary<string, List<FigureDTO>>();

            foreach (var i in grouplist)
            {
                List<FigureDTO> figures = new List<FigureDTO>();
                foreach (var f in i.Value)
                {
                    figures.Add(new FigureDTO(f.Id, f.Name, f.Universe, f.Series, f.Character, f.Price, ""));

                }
                listDTO.Add(i.Key, figures);
            }
            DataChanged?.Invoke(new EntityEventArgs(GetData().ReadGroupList(),listDTO,SumCollectionFigure(),GetData().ReadUniverse()));
            return grouplist;
        }

        
        public Dictionary<string, decimal> SumCollectionFigure()
        {
            return BusinessLogic.SumCollectionFigureBusiness();
        }

        public bool UpgradeFigure(int id, decimal coef)
        {
            bool flag = BusinessLogic.UpgradeFigureBusiness(id, coef, (decimal)rnd.NextDouble() <= Data.CalcChance(coef));
            DataChanged?.Invoke(new EntityEventArgs(GetData().ReadGroupList(), GetDTO(), SumCollectionFigure(), GetData().ReadUniverse()));
            return flag;
        }

        
    }
}
