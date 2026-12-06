using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms
{
    public partial class UpdateForm : Form, IUpdateView
    {
        private DataDTO Data;

        public event Action<EntityEventArgs> UpdateButtonClick;
        public UpdateForm(DataDTO data)
        {
            InitializeComponent();
            Data = data;
            UniverseBox.Items.AddRange(data.UniverseList);
            InitializeFigure(Data.Figure);

        }

        public void ShowError(string message)
        {
            MessageBox.Show(message);
        }


        public void CloseView()
        {
            this.Close();
        }

        public void OpenView()
        {
            this.ShowDialog();
        }
        private void InitializeFigure(FigureDTO entity)
        {
            NameBox.Text = entity.Name;
            CharacterBox.Text = entity.Character;
            SeriesBox.Text = entity.Series;
            UniverseBox.Text = entity.Universe;
            UniverseBox.SelectedItem = UniverseBox.Text;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(NameBox.Text) || String.IsNullOrWhiteSpace(UniverseBox.Text) || String.IsNullOrWhiteSpace(CharacterBox.Text) || String.IsNullOrWhiteSpace(SeriesBox.Text))
            {
                MessageBox.Show("Для изменения фигурки нужно заполнить все поля");
            }
            else
            {
                EntityEventArgs figure = new EntityEventArgs(Data.Figure.Id,NameBox.Text,UniverseBox.Text,SeriesBox.Text,CharacterBox.Text,Data.Figure.Price);

                UpdateButtonClick?.Invoke(figure);

            }
        }
    }
}
