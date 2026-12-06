using Model;
using Ninject;
using Shared;


namespace WinForms
{
    public partial class MainForm : Form, IView
    {

        public event Action AddDataEvent;

        public event Action DeleteDataEvent;
        public MainForm()
        {
            InitializeComponent();
            SortBox.Items.AddRange(logic.GetData().ReadGroupList());
            SortBox.SelectedItem = SortBox.Items[0];
            UpdateMainForm();
        }

        public void RedrawForm(EntityEventArgs entities)
        {

        }

        public void showAddForm()
        {

        }

        public void showUpdateForm()
        {

        }

        public void showUpgradeForm()
        {

        }
        private void InitializeSumCollec()
        {
            Dictionary<string, decimal> sumList = logic.SumCollectionFigure();
            SumAllBox.Text = sumList.Sum(i => i.Value).ToString() + "$";
            SumMarvelBox.Text = sumList["Marvel"].ToString() + "$";
            SumDCBox.Text = sumList["DC"].ToString() + "$";
            SumAnimeBox.Text = sumList["Anime"].ToString() + "$";
            SumGameBox.Text = sumList["Game"].ToString() + "$";
        }

        private void InitializeList()
        {
            listFigure.Items.Clear();
            if (SortBox.Text == "")
            {
                listFigure.Groups.Clear();
                foreach (var figure in logic.ReadFigures())
                {
                    ListViewItem item = new ListViewItem(figure.Id.ToString());
                    item.SubItems.Add(figure.Name);
                    item.SubItems.Add(figure.Universe);
                    item.SubItems.Add(figure.Series);
                    item.SubItems.Add(figure.Character);
                    item.SubItems.Add(figure.Price.ToString() + "$");
                    item.Tag = figure;
                    listFigure.Items.Add(item);
                }
            }
            else
            {
                Dictionary<string, List<Figure>> list = logic.GroupFigure(SortBox.Text);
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
            }
        }
        private void UpdateMainForm()
        {
            InitializeSumCollec();
            InitializeList();

        }
        private void CreateButton_Click(object sender, EventArgs e)
        {
            AddForm form = new AddForm();
            form.ShowDialog();
            AddDataEvent?.Invoke();
            UpdateMainForm();

        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < listFigure.SelectedItems.Count; i++)
                {
                    var item = listFigure.SelectedItems[i].Tag;
                    if (item is Figure figure)
                    {
                        logic.FigureRemove(figure.Id);
                    }
                }
            }
            catch (ArgumentException)
            {
                MessageBox.Show("Фигурки с данным Id не существует или вы не выбрали фигурку");
            }
            UpdateMainForm();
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
                UpdateForm form = new UpdateForm(item.Index, logic);
                form.ShowDialog();
            }
            UpdateMainForm();
        }

        private void SortBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMainForm();
        }

        private void UpgradeButton_Click(object sender, EventArgs e)
        {
            if (logic.ReadFigures().Count == 0)
            {
                MessageBox.Show("У вас нет фигурок");
            }
            else
            {
                UpgradeForm form = new UpgradeForm(logic);
                form.ShowDialog();
                UpdateMainForm();
            }
        }
    }
}
