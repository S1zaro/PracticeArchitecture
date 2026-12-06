using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Shared;

namespace WinForms
{
    public partial class AddForm : Form, IView
    {

        public event Action AddDataEvent;
        
        public event Action DeleteDataEvent;
        public void RedrawForm(EntityEventArgs);
        public AddForm()
        {
            this.logic = logic;
            InitializeComponent();
            UniverseBox.Items.AddRange(logic.GetData().ReadUniverse().ToArray());
        }

        private void CreateFigure()
        {
            try
            {
                logic.FigureAdd(NameBox.Text, UniverseBox.Text, SeriesBox.Text, CharacterBox.Text);

                this.Close();

            }
            catch (ArgumentException)
            {
                MessageBox.Show("Имя занято");
            }
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(NameBox.Text) || String.IsNullOrWhiteSpace(UniverseBox.Text) || String.IsNullOrWhiteSpace(CharacterBox.Text) || String.IsNullOrWhiteSpace(SeriesBox.Text))
            {
                MessageBox.Show("Для создания фигурки нужно заполнить все поля");
            }
            else
            {
                CreateFigure();

            }
        }

      
    }
}
