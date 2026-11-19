using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic;
using Model;
using Shared;

namespace Presenter
{
    public class FigurePresenter
    {
        private ILogic<Figure> logic;

        public FigurePresenter(IView view, ILogic<Figure> logic)
        {
            this.logic = logic;

        }
    }
}
