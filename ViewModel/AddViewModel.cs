using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic;
using Shared;

namespace ViewModel
{
    public class AddViewModel : ViewModel
    {
        private ILogic<Figure> logic {  get; set;  }

        public string[] UniverseList { get; set; }


        public string error { get; set; }
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
                error = "";
                OnPropertyChanged(nameof(error));
                AddButtonClick.CheckCanExecute();
            }
        }
        private string _name;
        public string Universe
        {
            get
            {
                return _universe;
            }
            set
            {
                _universe = value;
                AddButtonClick.CheckCanExecute();
            }
        }
        private string _universe;
        public string Series
        {
            get
            {
                return _series;
            }
            set
            {
                _series = value;
                AddButtonClick.CheckCanExecute();
            }
        }
        private string _series;
        public string Character
        {
            get
            {
                return _character;
            }
            set
            {
                _character = value;
                AddButtonClick.CheckCanExecute();
            }
        }
        private string _character;

        public RelayCommand AddButtonClick { get; set; }
        public AddViewModel(ILogic<Figure> logic)
        {
            this.logic = logic;
            AddButtonClick = new RelayCommand(AddFigure, CanAddFigure);
            Start();
        }

        public override void Start()
        {
            UniverseList = logic.GetData().ReadUniverse();
            OnPropertyChanged(nameof(UniverseList));
        }

        private void AddFigure()
        {
            Figure figure = new Figure(0,Name, Universe,Series,Character,0);
            try
            {
                logic.FigureAdd(figure);
                CloseWindow?.Invoke(this);

            }
            catch (ArgumentException)
            {
                error = "Имя занято";
                OnPropertyChanged(nameof(error));
            }
        }
        
        private bool CanAddFigure()
        {
            if (String.IsNullOrWhiteSpace(Name) || String.IsNullOrWhiteSpace(Series) || String.IsNullOrWhiteSpace(Character) || String.IsNullOrWhiteSpace(Universe) || !String.IsNullOrEmpty(error))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
