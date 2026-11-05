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
    public partial class UpgradeForm : Form
    {
        private ILogic logic;
        public UpgradeForm(ILogic logic)
        {
            InitializeComponent();
            this.logic = logic;
            InitializeList();
            ChangeBar();
        }

        private void ChangeBar()
        {
            decimal chance = logic.GetData().CalcChance(CoefBox.Value) * 100;
            ChanceBar.Value = (int)chance;
        }

        private void InitializeList()
        {
            ListUpgradeFigure.Items.Clear();
            foreach (var figure in logic.ReadFigures())
            {
                ListViewItem item = new ListViewItem(figure.Id.ToString());
                item.SubItems.Add(figure.Name);
                item.SubItems.Add(figure.Universe);
                item.SubItems.Add(figure.Series);
                item.SubItems.Add(figure.Character);
                item.SubItems.Add(figure.Price.ToString() + "$");
                item.Tag = figure;
                ListUpgradeFigure.Items.Add(item);
            }
        }

        private void CoefBox_ValueChanged(object sender, EventArgs e)
        {
            ChangeBar();
            if (ListUpgradeFigure.SelectedItems.Count > 0)
            {
                var item = ListUpgradeFigure.SelectedItems[0].Tag;
                if (item is Figure figure)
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
            if (item is Figure figure)
            {
                bool flag = logic.UpgradeFigure(figure.Id, CoefBox.Value);
                if (flag)
                {
                    MessageBox.Show("Улучшение прошло успешно!");
                }
                else
                {
                    MessageBox.Show("Улучшение провалено(((");
                }
            }
            else
            {
                MessageBox.Show("Данной фигурки не найдено");
            }
            this.Close();
        }
    }
}
