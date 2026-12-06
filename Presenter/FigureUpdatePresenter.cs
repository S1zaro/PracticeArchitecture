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
    public class FigureUpdatePresenter
    {
        private ILogic<Figure> logic;
        private IUpdateView view;

        public FigureUpdatePresenter(IUpdateView view, ILogic<Figure> logic)
        {
            this.logic = logic;
            this.view = view;
            view.UpdateButtonClick += UpdateData;


        }

        private void UpdateData(EntityEventArgs entity)
        {
            try
            {
                Figure figure = new Figure(entity.Id, entity.Name, entity.Universe, entity.Series, entity.Character, entity.Price);
                logic.FigureUpdate(figure);
                view.CloseView();
            }
            catch (ArgumentException)
            {
                view.ShowError("Данное название фигурки уже существует, введите другое");
            }
        }

    }
}
