using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ninject;
using Shared;


namespace WindowsForms
{
    public partial class MainForm : Form, IView
    {

        public event Action<EntityEventArgs> AddButtonEvent;

        public event Action<EntityEventArgs> DeleteDataEvent;

        public event Action<EntityEventArgs> UpdateButtonEvent;

        public event Action<EntityEventArgs> UpgradeButtonEvent;

        public event Action<EntityEventArgs> FilterSelectedEvent;

        private DataDTO Data;
        public MainForm(DataDTO data)
        {
            InitializeComponent();
            Data = data;
            SortBox.Items.AddRange(Data.ListData);
            SortBox.SelectedItem = SortBox.Items[0];
            RedrawForm(Data);
        }

        public void RedrawForm(DataDTO info)
        {
            InitializeSumCollec(info);
            InitializeList(info);
            Data = info;
        }

        public string GetGroupValue()
        {
            return SortBox.Text;
        }
        private void InitializeSumCollec(DataDTO info)
        {
            Dictionary<string, decimal> sumList = info.SumCollect;
            SumAllBox.Text = sumList.Sum(i => i.Value).ToString() + "$";
            SumMarvelBox.Text = sumList["Marvel"].ToString() + "$";
            SumDCBox.Text = sumList["DC"].ToString() + "$";
            SumAnimeBox.Text = sumList["Anime"].ToString() + "$";
            SumGameBox.Text = sumList["Game"].ToString() + "$";
        }

        private void InitializeList(DataDTO info)
        {
            listFigure.Items.Clear();
            listFigure.Groups.Clear();
            var list = info.GroupList;
            foreach (var k in list)
            {
                var listgroup = new ListViewGroup($"{SortBox.Text}: {k.Key}");
                listFigure.Groups.Add(listgroup);
                foreach (var v in k.Value)
                {
                    ListViewItem item = new ListViewItem(v.Id.ToString());
                    item.SubItems.Add(v.Name);
                    item.SubItems.Add(v.Universe);
                    item.SubItems.Add(v.Series);
                    item.SubItems.Add(v.Character);
                    item.SubItems.Add(v.Price.ToString() + "$");
                    item.Tag = v;
                    item.Group = listgroup;
                    listFigure.Items.Add(item);
                }
            }
            listFigure.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }

        public IAddView OpenAddView(DataDTO data)
        {
            AddForm form = new AddForm(data);
            return form;
        }

        public IUpdateView OpenUpdateView(DataDTO data)
        {
            UpdateForm form = new UpdateForm(data);
            return form;
        }

        public IUpgradeView OpenUpgradeView(DataDTO data)
        {
            UpgradeForm form = new UpgradeForm(data);
            return form;
        }
        private void CreateButton_Click(object sender, EventArgs e)
        {
            EntityEventArgs args = new EntityEventArgs(Data.UniverseList);
            AddButtonEvent?.Invoke(args);

        }
        public void ShowError(string message)
        {
            MessageBox.Show(message);
        }
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            var item = listFigure.SelectedItems[0].Tag;
            if (item is FigureDTO figure)
            {
                EntityEventArgs args = new EntityEventArgs(figure.Id);
                DeleteDataEvent?.Invoke(args);
            }
            
        }

        private void ChangeButton_Click(object sender, EventArgs e)
        {

            if (listFigure.SelectedItems.Count == 0)
            {
                MessageBox.Show("Сначала выделите фигурку, которую хоитие изменить");
            }
            else
            {
                ListViewItem item = listFigure.SelectedItems[0];
                if (item.Tag is FigureDTO figure)
                {
                    EntityEventArgs args = new EntityEventArgs(figure.Id,figure.Name,figure.Universe,figure.Series,figure.Character,figure.Price,Data.UniverseList);
                    UpdateButtonEvent?.Invoke(args);
                }
            }
        }

        private void SortBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            EntityEventArgs args = new EntityEventArgs(SortBox.Text);
            FilterSelectedEvent?.Invoke(args);
        }

        private void UpgradeButton_Click(object sender, EventArgs e)
        {
            if (listFigure.Items.Count == 0)
            {
                MessageBox.Show("У вас нет фигурок");
            }
            else
            {
                EntityEventArgs args = new EntityEventArgs(Data.GroupList);
                UpgradeButtonEvent?.Invoke(args);
            }
        }
    }
}
