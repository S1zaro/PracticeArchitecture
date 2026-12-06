using BusinessLogic;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presenter
{
    public class FigureUpgradePresenter
    {
        private ILogic<Figure> logic;
        private IUpgradeView view;

        public FigureUpgradePresenter(IUpgradeView view, ILogic<Figure> logic)
        {
            this.logic = logic;
            this.view = view;
            view.UpgradeButtonClick += UpgradeData;
            view.ChangeBarEvent += ChangeBarData;

        }

        private void UpgradeData(EntityEventArgs entity)
        {
            bool flag = logic.UpgradeFigure(entity.Id, entity.Coef);
            if (flag)
            {
                view.ShowError("Улучшение прошло успешно!");
                view.CloseView();
            }
            else
            {
                view.ShowError("Улучшение провалено(((");
                view.CloseView();
            }

        }

        private decimal ChangeBarData(decimal coef)
        {
            return logic.GetData().CalcChance(coef) * 100;
        }
    }
}
