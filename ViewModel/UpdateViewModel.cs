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
    public class UpdateViewModel : ViewModel
    {
        private ILogic<Figure> logic { get; set; }

        public string[] UniverseList { get; set; }

        public FigureDTO UpdateFigure { get; set; }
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
                UpdateButtonClick.CheckCanExecute();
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
                UpdateButtonClick.CheckCanExecute();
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
                UpdateButtonClick.CheckCanExecute();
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
                UpdateButtonClick.CheckCanExecute();
            }
        }
        private string _character;

        public RelayCommand UpdateButtonClick { get; set; }
        public UpdateViewModel(ILogic<Figure> logic, FigureDTO figure)
        {
            this.logic = logic;
            UpdateFigure = figure;
            UpdateButtonClick = new RelayCommand(Update, CanUpdate);
            Start();
        }

        public override void Start()
        {
            _name = UpdateFigure.Name;
            _series = UpdateFigure.Series;
            _universe = UpdateFigure.Universe;
            _character = UpdateFigure.Character;
            UniverseList = logic.GetData().ReadUniverse();
            OnPropertyChanged(nameof(Universe));
        }

        private bool CanUpdate()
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
        private void Update()
        {
            try
            {
                Figure newFigure = new Figure(UpdateFigure.Id, Name, Universe, Series, Character, UpdateFigure.Price);
                logic.FigureUpdate(newFigure);
                UpdateFigure.Name = Name;
                UpdateFigure.Character = Character;
                UpdateFigure.Series = Series;
                UpdateFigure.Universe = Universe;
                CloseWindow?.Invoke(this);

            }
            catch (ArgumentException)
            {
                error = "Имя занято";
                OnPropertyChanged(nameof(error));
            }
        }

    }
}
