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
    public partial class UpgradeForm : Form, IUpgradeView
    {
        public event Action<EntityEventArgs> UpgradeButtonClick;
        public event Func<decimal, decimal> ChangeBarEvent;


        public UpgradeForm(DataDTO data)
        {
            InitializeComponent();
            InitializeList(data);
            ChangeBar();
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
        private void ChangeBar()
        {
            decimal chance = 0;
            if (ChangeBarEvent != null)
            {
                chance = ChangeBarEvent.Invoke(CoefBox.Value);
            }
            ChanceBar.Value = (int)chance;
        }

        private void InitializeList(DataDTO data)
        {
            ListUpgradeFigure.Items.Clear();
            var list = data.GroupList;
            foreach (var k in list)
            { 
                foreach (var v in k.Value)
                {
                    ListViewItem item = new ListViewItem(v.Id.ToString());
                    item.SubItems.Add(v.Name);
                    item.SubItems.Add(v.Universe);
                    item.SubItems.Add(v.Series);
                    item.SubItems.Add(v.Character);
                    item.SubItems.Add(v.Price.ToString() + "$");
                    item.Tag = v;
                    ListUpgradeFigure.Items.Add(item);
                }
            }
            ListUpgradeFigure.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }

        private void CoefBox_ValueChanged(object sender, EventArgs e)
        {
            ChangeBar();
            if (ListUpgradeFigure.SelectedItems.Count > 0)
            {
                var item = ListUpgradeFigure.SelectedItems[0].Tag;
                if (item is FigureDTO figure)
                {
                    PriceUpBox.Text = $"{figure.Price} -> {figure.Price * CoefBox.Value}";
                }
            }
            else
            {
                PriceUpBox.Text = "";
            }
        }

        private void ListUpgradeFigure_SelectedIndexChanged(object sender, EventArgs e)
        {
            CoefBox_ValueChanged(sender, e);
        }

        private void UpgradeButton_Click(object sender, EventArgs e)
        {
            var item = ListUpgradeFigure.SelectedItems[0].Tag;
            if (item is FigureDTO figure)
            {
                EntityEventArgs args = new EntityEventArgs(figure.Id, CoefBox.Value);
                UpgradeButtonClick?.Invoke(args);
            }
            else
            {
                MessageBox.Show("Данной фигурки не найдено");
            }
            this.Close();
        }
    }
}
