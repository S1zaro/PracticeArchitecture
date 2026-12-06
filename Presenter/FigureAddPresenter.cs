using BusinessLogic;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms;

namespace Presenter
{
    internal class FigureAddPresenter
    {
        private ILogic<Figure> logic;
        private IAddView view;

        public FigureAddPresenter(IAddView view, ILogic<Figure> logic)
        {
            this.logic = logic;
            this.view = view;
            view.AddButtonClick += OnAddData;


        }

        private void OnAddData(EntityEventArgs entity)
        {
            Figure figure = new Figure(0,entity.Name, entity.Universe, entity.Series, entity.Character, 0);
            try
            {
                logic.FigureAdd(figure);
                view.CloseView();

            }
            catch (ArgumentException)
            {
                view.ShowError("Имя Занято");
            }
        }
    }
}
