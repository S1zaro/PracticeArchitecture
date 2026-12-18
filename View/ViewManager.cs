using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModel;

namespace View
{
    public class ViewManager
    {
        private Dictionary<ViewModel.ViewModel, BaseView> V_VM_Comparator = new Dictionary<ViewModel.ViewModel, BaseView>();
        private VMManager Vmmanager { get; set; }

        public ViewManager()
        {
            Vmmanager = new VMManager();
            Vmmanager.ViewReadyEvent += Render;
            Vmmanager.ViewCloseEvent += Close;
            Vmmanager.Start();
        }

        private void Render(ViewModel.ViewModel vm)
        {
            BaseView window = null;
            switch(vm)
            {
                case MainViewModel curVM:
                    window = new MainWindow();
                    break;
                case AddViewModel curVM:
                    window = new AddWindow();
                    break;
                case UpdateViewModel curVM:
                    window = new UpdateWindow();
                    break;
                case UpgradeViewModel curVM:
                    window = new UpgradeWindow();
                    break;
            }
            V_VM_Comparator.Add(vm, window);
            window.DataContext = vm;
            window.ShowDialog();
        }

        /// <summary>
        /// Метод закрывающий окно
        /// </summary>
        /// <param name="vm">ViewModel окна, требующая закрытия</param>
        public void Close(ViewModel.ViewModel vm)
        {
            BaseView view = V_VM_Comparator[vm];
            view.Close();
            V_VM_Comparator.Remove(vm);
        }
    }
}
