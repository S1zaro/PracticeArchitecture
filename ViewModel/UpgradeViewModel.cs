using BusinessLogic;
using Model;
using Ninject.Planning.Bindings;
using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UpgradeViewModel : ViewModel
    {
        private ILogic<Figure> logic { get; set; }

        public BindingList<FigureDTO> Figures { get; set; }


        public bool UpgradeResult;

        public RelayCommand UpgradeButtonClick { get; set; }
        public decimal Coef
        {
            get
            {
                return _coef;
            }
            set
            {
                _coef = value;
                OnPropertyChanged(nameof(Coef));
                if (_selectedFigure != null)
                {
                    UpgradeInfo = $"{_selectedFigure.Price} -> {_selectedFigure.Price * _coef}";
                    ProcentBar = logic.GetData().CalcChance(_coef) * 100;
                    OnPropertyChanged(nameof(ProcentBar));
                    OnPropertyChanged(nameof(UpgradeInfo));
                }
            }
        }

        public string UpgradeInfo { get; set; }
        public decimal ProcentBar { get; set; }
        public FigureDTO SelectedFigure
        {
            get
            {
                return _selectedFigure;
            }
            set
            {
                _selectedFigure = value;
                UpgradeInfo = $"{_selectedFigure.Price} -> {_selectedFigure.Price * _coef}";
                ProcentBar = logic.GetData().CalcChance(Coef) *100;
                OnPropertyChanged(nameof(ProcentBar));
                OnPropertyChanged(nameof(UpgradeInfo));
                UpgradeButtonClick.CheckCanExecute();
            }
        }
        private FigureDTO _selectedFigure;
        private decimal _coef;

        public UpgradeViewModel(ILogic<Figure> logic)
        {
            this.logic = logic;
            Figures = new BindingList<FigureDTO>();
            UpgradeButtonClick = new RelayCommand(UpgradeFigure, CanUpgrade);
            Start();
        }

        public override void Start()
        {
            _coef = 1.5m;
            var dict = logic.GroupFigure("");
            foreach (var figures in dict)
            {
                foreach (var figure in figures.Value)
                {
                    FigureDTO fig = new FigureDTO(figure.Id, figure.Name, figure.Universe, figure.Series, figure.Character, figure.Price, figures.Key);
                    Figures.Add(fig);
                }
            }
        }

        private bool CanUpgrade()
        {
            if (SelectedFigure == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private void UpgradeFigure()
        {
            UpgradeResult = logic.UpgradeFigure(SelectedFigure.Id, Coef);
            CloseWindow?.Invoke(this);
        }
    }
}
