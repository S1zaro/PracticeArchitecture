using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ninject;
using Shared;
using Model;

namespace ViewModel
{
    public class VMManager
    {
        public event Action<ViewModel> ViewReadyEvent;
        public event Action<ViewModel> ViewCloseEvent;
        private MainViewModel mainVM;
        
        public ILogic<Figure> logic {  get; set; }
        public VMManager()
        {

            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            logic = ninjectKernel.Get<ILogic<Figure>>();
        }

        /// <summary>
        /// Метод создания MainViewModel для главного окна
        /// </summary>
        public void Start()
        {
            MainViewModel viewModel = new MainViewModel(logic,this);
            mainVM = viewModel;
            logic.DataChanged += mainVM.Redraw;
            ViewReadyEvent?.Invoke(viewModel);
        }

        /// <summary>
        /// Метод создания ViewModel окна добавления
        /// </summary>
        public void AddMenuStart()
        {
            AddViewModel viewModel = new AddViewModel(logic);
            viewModel.CloseWindow += SendCloseVM;
            ViewReadyEvent?.Invoke(viewModel);
        }

        /// <summary>
        /// Метод создания UpdateViewModel для окна обновления
        /// </summary>
        /// <param name="figure">объект на изменение</param>
        public void UpdateMenuStart(FigureDTO figure)
        {
            UpdateViewModel viewModel = new UpdateViewModel(logic,figure);
            viewModel.CloseWindow += SendCloseVM;
            ViewReadyEvent?.Invoke(viewModel);
        }

        /// <summary>
        /// Метод создания UpgradeViewModel для окна улучшения
        /// </summary>
        public void UpgradeMenuStart()
        {
            UpgradeViewModel viewModel = new UpgradeViewModel(logic);
            viewModel.CloseWindow += SendCloseVM;
            ViewReadyEvent?.Invoke(viewModel);
        }

        private void SendCloseVM(ViewModel vm)
        {
            ViewCloseEvent?.Invoke(vm);
        }

       
    }
}
