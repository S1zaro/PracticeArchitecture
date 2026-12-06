using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Shared;

namespace WindowsForms
{
    public partial class AddForm : Form, IAddView
    {

        public event Action<EntityEventArgs> AddButtonClick;
        
        public AddForm(DataDTO universes)
        {
            InitializeComponent();
            UniverseBox.Items.AddRange(universes.UniverseList);
        }


        private void CreateButton_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(NameBox.Text) || String.IsNullOrWhiteSpace(UniverseBox.Text) || String.IsNullOrWhiteSpace(CharacterBox.Text) || String.IsNullOrWhiteSpace(SeriesBox.Text))
            {
                MessageBox.Show("Для создания фигурки нужно заполнить все поля");
            }
            else
            {
                EntityEventArgs args = new EntityEventArgs(NameBox.Text,UniverseBox.Text,SeriesBox.Text,CharacterBox.Text);
                AddButtonClick?.Invoke(args);

            }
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

      
    }
}
