using BusinessLogic;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms;

namespace Presenter
{
    public class FigurePresenter
    {
        private ILogic<Figure> logic;

        private IView view;

        public FigurePresenter(IView view, ILogic<Figure> logic)
        {
            this.logic = logic;
            this.view = view;
            logic.DataChanged += Redraw;

            view.AddButtonEvent += AddEvent;
            view.DeleteDataEvent += DeleteEvent;
            view.UpdateButtonEvent += UpdateEvent;
            view.FilterSelectedEvent += FilterChanged;
            view.UpgradeButtonEvent += UpgradeEvent;
        }

        private void Redraw(EntityEventArgs args)
        {
            DataDTO dataDTO = new DataDTO(args.list, args.ListFigure, args.SumCollect,args.UniverseList);
            view.RedrawForm(dataDTO);
        }

        private void AddEvent(EntityEventArgs args)
        {
            DataDTO list = new DataDTO(args.list);
            IAddView form = view.OpenAddView(list);
            FigureAddPresenter addPresenter = new FigureAddPresenter(form, logic);
            form.OpenView();
            
        }

        private void DeleteEvent(EntityEventArgs args)
        {
            try
            {
                logic.FigureRemove(args.Id);
            }
            catch (ArgumentException)
            {
                view.ShowError("Фигурки с данным Id не существует или вы не выбрали фигурку");
            }
        }

        private void UpdateEvent(EntityEventArgs entity)
        {
            FigureDTO figureDTO = new FigureDTO(entity.Id,entity.Name,entity.Universe,entity.Series,entity.Character,entity.Price,"");
            DataDTO dataDTO = new DataDTO(figureDTO, entity.list);
            IUpdateView form = view.OpenUpdateView(dataDTO);
            FigureUpdatePresenter updatePresenter = new FigureUpdatePresenter(form, logic);
            form.OpenView();

        }

        private void FilterChanged(EntityEventArgs args)
        {
            logic.GroupFigure(args.groupText);
        }

        private void UpgradeEvent(EntityEventArgs args)
        {
            DataDTO data = new DataDTO(args.ListFigure);
            IUpgradeView form = view.OpenUpgradeView(data);
            FigureUpgradePresenter upgradePresenter = new FigureUpgradePresenter(form, logic);
            form.OpenView();
        }
    }
}
