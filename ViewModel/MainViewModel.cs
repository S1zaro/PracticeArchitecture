using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using BusinessLogic;
using Model;
using System.ComponentModel;

namespace ViewModel
{
    public class MainViewModel : ViewModel
    {
        private ILogic<Figure> logic { get; set; }
        private VMManager vmmanager { get; set; }
        public BindingList<FigureDTO> Figures { get; set; }

        public RelayCommand ShowAddMenu { get; set; }
        public RelayCommand ShowUpdateMenu { get; set; }
        public RelayCommand DeleteAction { get; set; }
        public RelayCommand ShowUpgradeMenu { get; set; }
        
        public string SelectedGroupValue
        {
            get
            {
                return _selectedGroup;
            }
            set
            {
                _selectedGroup = value;
                SelectedGroup(_selectedGroup);
            }
        }

        private string _selectedGroup;
        public string[] GroupValues { get; set; }

        public FigureDTO SelectedFigure
        {
            get
            {
                return _selectedFigure;
            }
            set
            {
                _selectedFigure = value;
                DeleteAction.CheckCanExecute();
                ShowUpdateMenu.CheckCanExecute();
            }
        }
        private FigureDTO _selectedFigure;

        public decimal AllSum { get; set; }
        public decimal MarvelSum { get; set; }
        public decimal DCSum { get; set; }
        public decimal GameSum { get; set; }
        public decimal AnimeSum { get; set; }
        public MainViewModel(ILogic<Figure> logic, VMManager manager)
        {
            this.logic = logic;
            vmmanager = manager;
            Figures = new BindingList<FigureDTO>();
            ShowAddMenu = new RelayCommand(AddMenu);
            DeleteAction = new RelayCommand(DeleteFigure, CheckSelectedItem);
            ShowUpdateMenu = new RelayCommand(UpdateMenu, CheckSelectedItem);
            ShowUpgradeMenu = new RelayCommand(UpgradeMenu, CanUpgrade);
            Start();
        }


        public override void Start()
        {
            GroupValues = logic.GetData().ReadGroupList();
            OnPropertyChanged(nameof(GroupValues));

            Figures.Clear();
            var dict = logic.GroupFigure("");
            foreach (var figures in dict)
            {
                foreach (var figure in figures.Value)
                {
                    FigureDTO fig = new FigureDTO(figure.Id, figure.Name, figure.Universe, figure.Series, figure.Character, figure.Price, figures.Key);
                    Figures.Add(fig);
                }
            }

            Dictionary<string, decimal> sumcollect = logic.SumCollectionFigure();
            AllSum = sumcollect.Values.Sum();
            OnPropertyChanged(nameof(AllSum));
            MarvelSum = sumcollect["Marvel"];
            OnPropertyChanged(nameof(MarvelSum));
            DCSum = sumcollect["DC"];
            OnPropertyChanged(nameof(DCSum));
            AnimeSum = sumcollect["Anime"];
            OnPropertyChanged(nameof(AnimeSum));
            GameSum = sumcollect["Game"];
            OnPropertyChanged(nameof(GameSum));

        }
        
        /// <summary>
        /// Метод синхронизирующий данные ViewModel с моделью
        /// </summary>
        /// <param name="args">Измененные данные</param>
        public void Redraw(EntityEventArgs args)
        {
            Figures.Clear();
            var dict = args.ListFigure;
            foreach (var figures in dict)
            {
                foreach (var figure in figures.Value)
                {
                    FigureDTO fig = new FigureDTO(figure.Id, figure.Name, figure.Universe, figure.Series, figure.Character, figure.Price, figures.Key);
                    Figures.Add(fig);
                }
            }
            Dictionary<string, decimal> sumcollect = args.SumCollect;
            AllSum = sumcollect.Values.Sum();
            OnPropertyChanged(nameof(AllSum));
            MarvelSum = sumcollect["Marvel"];
            OnPropertyChanged(nameof(MarvelSum));
            DCSum = sumcollect["DC"];
            OnPropertyChanged(nameof(DCSum));
            AnimeSum = sumcollect["Anime"];
            OnPropertyChanged(nameof(AnimeSum));
            GameSum = sumcollect["Game"];
            OnPropertyChanged(nameof(GameSum));
        } 


        private void SelectedGroup(string value)
        {
            logic.GroupFigure(value);
        }

        private void AddMenu()
        {
            vmmanager.AddMenuStart();
        }
        private bool CheckSelectedItem()
        {
            if (SelectedFigure != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void DeleteFigure()
        {
            logic.FigureRemove(SelectedFigure.Id);
        }

        private void UpdateMenu()
        {
            vmmanager.UpdateMenuStart(SelectedFigure);
        }

        private void UpgradeMenu()
        {
            vmmanager.UpgradeMenuStart();
        }

        private bool CanUpgrade()
        {
            if (Figures.Count == 0)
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
