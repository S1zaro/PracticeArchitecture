using DataAccessLayer;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class BusinessLogic : IBusinessLogic
    {
        private IRepository<Figure> Repository { get; set; }

        private FigureLogicData Data { get; set; }
        public Dictionary<string, List<Figure>> GroupFigureBusiness(string groupValue)
        {
            switch (groupValue)
            {
                case "Серия":
                    return Repository.ReadAll().GroupBy(i => i.Series).OrderBy(g => g.Key).ToDictionary(k => k.Key, k => k.ToList());
                case "Персонаж":
                    return Repository.ReadAll().GroupBy(i => i.Character).OrderBy(g => g.Key).ToDictionary(k => k.Key, k => k.ToList());
                case "":
                    return Repository.ReadAll().GroupBy(i => i.Id.ToString()).OrderBy(g => g.Key).ToDictionary(k => k.Key, k => k.ToList());
                default:
                    throw new ArgumentException();
            }
        }

        public Dictionary<string, decimal> SumCollectionFigureBusiness()
        {
            Dictionary<string, decimal> sumDic = Repository.ReadAll().ToList().Where(i=>i.Universe != null).GroupBy(i => i.Universe).ToDictionary(k => k.Key, k => k.Sum(s => s.Price));
            foreach (string univ in Data.ReadUniverse())
            {
                if (!sumDic.ContainsKey(univ))
                {
                    sumDic.Add(univ, 0);
                }
            }
            return sumDic;
        }

        public bool UpgradeFigureBusiness(int id, decimal coef, bool flag)
        {
            Figure figureUpgrade = Repository.ReadById(id);
            if (flag)
            {
                figureUpgrade.Price = figureUpgrade.Price * coef;
                Repository.Update(figureUpgrade);
                return true;
            }
            else
            {
                Repository.Delete(figureUpgrade);
                return false;
            }
        }
        public BusinessLogic(IRepository<Figure> repository, FigureLogicData data)
        {
            Repository = repository;
            Data = data;
        }
    }
}
