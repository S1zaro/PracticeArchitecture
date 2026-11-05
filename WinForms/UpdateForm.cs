using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BusinessLogic;
namespace WinForms
{
    public partial class UpdateForm : Form
    {
        private ILogic logic;
        private Figure FigureToUpadte;
        public UpdateForm(int index, ILogic logic)
        {
            this.logic = logic;
            InitializeComponent();
            FigureToUpadte = this.logic.ReadFigures()[index];
            UniverseBox.Items.AddRange(logic.GetData().ReadUniverse().ToArray());
            InitializeFigure();

        }

        private void InitializeFigure()
        {
            NameBox.Text = FigureToUpadte.Name;
            CharacterBox.Text = FigureToUpadte.Character;
            SeriesBox.Text = FigureToUpadte.Series;
            UniverseBox.Text = FigureToUpadte.Universe;
            UniverseBox.SelectedItem = UniverseBox.Text;
        }

        private void UpdateFigure()
        {
            try
            {
                logic.FigureUpdate(FigureToUpadte.Id, NameBox.Text, UniverseBox.Text, SeriesBox.Text, CharacterBox.Text, FigureToUpadte.Price);
                this.Close();
            }
            catch (ArgumentException)
            {
                MessageBox.Show("Данное название фигурки уже существует, введите другое");
            }
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(NameBox.Text) || String.IsNullOrWhiteSpace(UniverseBox.Text) || String.IsNullOrWhiteSpace(CharacterBox.Text) || String.IsNullOrWhiteSpace(SeriesBox.Text))
            {
                MessageBox.Show("Для изменения фигурки нужно заполнить все поля");
            }
            else
            {
                UpdateFigure();

            }
        }
    }
}
