using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using DataAccessLayer;
using Model;
using Ninject.Modules;
using WindowsForms;
using Shared;
using System.Windows.Forms;

namespace BusinessLogic
{
    public class SimpleConfigModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IRepository<Figure>>().To<EntityRepository<Figure>>().InSingletonScope();
            Bind<FigureLogicData>().To<FigureLogicData>().InSingletonScope();
            Bind<IBusinessLogic>().To<BusinessLogic>();
            Bind<ILogic<Figure>>().To<Logic<Figure>>();
        }
    }
}
