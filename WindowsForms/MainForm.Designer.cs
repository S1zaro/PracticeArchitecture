using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listFigure = new System.Windows.Forms.ListView();
            this.IdColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NameColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UniverseColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SeriesColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CharacterColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.PriceColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.createButton = new System.Windows.Forms.Button();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.ChangeButton = new System.Windows.Forms.Button();
            this.SortBox = new System.Windows.Forms.ComboBox();
            this.SortLabel = new System.Windows.Forms.Label();
            this.SumCollection = new System.Windows.Forms.Label();
            this.SumAllBox = new System.Windows.Forms.TextBox();
            this.SumMarvelBox = new System.Windows.Forms.TextBox();
            this.MarvelSumLabel = new System.Windows.Forms.Label();
            this.SumDCBox = new System.Windows.Forms.TextBox();
            this.DCSumLabel = new System.Windows.Forms.Label();
            this.SumAnimeBox = new System.Windows.Forms.TextBox();
            this.AnimeSumLabel = new System.Windows.Forms.Label();
            this.SumGameBox = new System.Windows.Forms.TextBox();
            this.GameSumLabel = new System.Windows.Forms.Label();
            this.UpgradeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listFigure
            // 
            this.listFigure.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.listFigure.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.IdColumn,
            this.NameColumn,
            this.UniverseColumn,
            this.SeriesColumn,
            this.CharacterColumn,
            this.PriceColumn});
            this.listFigure.FullRowSelect = true;
            this.listFigure.HideSelection = false;
            this.listFigure.Location = new System.Drawing.Point(23, 70);
            this.listFigure.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listFigure.Name = "listFigure";
            this.listFigure.Size = new System.Drawing.Size(574, 252);
            this.listFigure.TabIndex = 0;
            this.listFigure.UseCompatibleStateImageBehavior = false;
            this.listFigure.View = System.Windows.Forms.View.Details;
            // 
            // IdColumn
            // 
            this.IdColumn.Text = "Id";
            this.IdColumn.Width = 30;
            // 
            // NameColumn
            // 
            this.NameColumn.Text = "Название";
            this.NameColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NameColumn.Width = 124;
            // 
            // UniverseColumn
            // 
            this.UniverseColumn.Text = "Вселенная";
            this.UniverseColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.UniverseColumn.Width = 100;
            // 
            // SeriesColumn
            // 
            this.SeriesColumn.Text = "Серия";
            this.SeriesColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.SeriesColumn.Width = 125;
            // 
            // CharacterColumn
            // 
            this.CharacterColumn.Text = "Персонаж";
            this.CharacterColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.CharacterColumn.Width = 116;
            // 
            // PriceColumn
            // 
            this.PriceColumn.Text = "Цена";
            this.PriceColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.PriceColumn.Width = 76;
            // 
            // createButton
            // 
            this.createButton.Location = new System.Drawing.Point(603, 82);
            this.createButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.createButton.Name = "createButton";
            this.createButton.Size = new System.Drawing.Size(161, 37);
            this.createButton.TabIndex = 1;
            this.createButton.Text = "Создать Фигурку";
            this.createButton.UseVisualStyleBackColor = true;
            this.createButton.Click += new System.EventHandler(this.CreateButton_Click);
            // 
            // DeleteButton
            // 
            this.DeleteButton.Location = new System.Drawing.Point(603, 144);
            this.DeleteButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(161, 37);
            this.DeleteButton.TabIndex = 2;
            this.DeleteButton.Text = "Удалить Фигурку";
            this.DeleteButton.UseVisualStyleBackColor = true;
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // ChangeButton
            // 
            this.ChangeButton.Location = new System.Drawing.Point(603, 202);
            this.ChangeButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ChangeButton.Name = "ChangeButton";
            this.ChangeButton.Size = new System.Drawing.Size(161, 37);
            this.ChangeButton.TabIndex = 3;
            this.ChangeButton.Text = "Изменить Фигурку";
            this.ChangeButton.UseVisualStyleBackColor = true;
            this.ChangeButton.Click += new System.EventHandler(this.ChangeButton_Click);
            // 
            // SortBox
            // 
            this.SortBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SortBox.FormattingEnabled = true;
            this.SortBox.Location = new System.Drawing.Point(62, 36);
            this.SortBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SortBox.Name = "SortBox";
            this.SortBox.Size = new System.Drawing.Size(151, 24);
            this.SortBox.TabIndex = 6;
            this.SortBox.SelectedIndexChanged += new System.EventHandler(this.SortBox_SelectedIndexChanged);
            // 
            // SortLabel
            // 
            this.SortLabel.AutoSize = true;
            this.SortLabel.Location = new System.Drawing.Point(62, 18);
            this.SortLabel.Name = "SortLabel";
            this.SortLabel.Size = new System.Drawing.Size(130, 16);
            this.SortLabel.TabIndex = 7;
            this.SortLabel.Text = "Сгруппировать по:";
            // 
            // SumCollection
            // 
            this.SumCollection.AutoSize = true;
            this.SumCollection.Location = new System.Drawing.Point(23, 335);
            this.SumCollection.Name = "SumCollection";
            this.SumCollection.Size = new System.Drawing.Size(216, 16);
            this.SumCollection.TabIndex = 9;
            this.SumCollection.Text = "Общая сумма вашей коллекции: ";
            // 
            // SumAllBox
            // 
            this.SumAllBox.Location = new System.Drawing.Point(268, 335);
            this.SumAllBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SumAllBox.Name = "SumAllBox";
            this.SumAllBox.ReadOnly = true;
            this.SumAllBox.Size = new System.Drawing.Size(125, 22);
            this.SumAllBox.TabIndex = 10;
            // 
            // SumMarvelBox
            // 
            this.SumMarvelBox.Location = new System.Drawing.Point(143, 367);
            this.SumMarvelBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SumMarvelBox.Name = "SumMarvelBox";
            this.SumMarvelBox.ReadOnly = true;
            this.SumMarvelBox.Size = new System.Drawing.Size(125, 22);
            this.SumMarvelBox.TabIndex = 12;
            // 
            // MarvelSumLabel
            // 
            this.MarvelSumLabel.AutoSize = true;
            this.MarvelSumLabel.Location = new System.Drawing.Point(20, 367);
            this.MarvelSumLabel.Name = "MarvelSumLabel";
            this.MarvelSumLabel.Size = new System.Drawing.Size(108, 16);
            this.MarvelSumLabel.TabIndex = 11;
            this.MarvelSumLabel.Text = "Marvel-фигурки";
            // 
            // SumDCBox
            // 
            this.SumDCBox.Location = new System.Drawing.Point(406, 370);
            this.SumDCBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SumDCBox.Name = "SumDCBox";
            this.SumDCBox.ReadOnly = true;
            this.SumDCBox.Size = new System.Drawing.Size(125, 22);
            this.SumDCBox.TabIndex = 14;
            // 
            // DCSumLabel
            // 
            this.DCSumLabel.AutoSize = true;
            this.DCSumLabel.Location = new System.Drawing.Point(283, 370);
            this.DCSumLabel.Name = "DCSumLabel";
            this.DCSumLabel.Size = new System.Drawing.Size(86, 16);
            this.DCSumLabel.TabIndex = 13;
            this.DCSumLabel.Text = "DC-фигурки";
            // 
            // SumAnimeBox
            // 
            this.SumAnimeBox.Location = new System.Drawing.Point(146, 399);
            this.SumAnimeBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SumAnimeBox.Name = "SumAnimeBox";
            this.SumAnimeBox.ReadOnly = true;
            this.SumAnimeBox.Size = new System.Drawing.Size(125, 22);
            this.SumAnimeBox.TabIndex = 16;
            // 
            // AnimeSumLabel
            // 
            this.AnimeSumLabel.AutoSize = true;
            this.AnimeSumLabel.Location = new System.Drawing.Point(23, 399);
            this.AnimeSumLabel.Name = "AnimeSumLabel";
            this.AnimeSumLabel.Size = new System.Drawing.Size(105, 16);
            this.AnimeSumLabel.TabIndex = 15;
            this.AnimeSumLabel.Text = "Anime-фигурки";
            // 
            // SumGameBox
            // 
            this.SumGameBox.Location = new System.Drawing.Point(406, 397);
            this.SumGameBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SumGameBox.Name = "SumGameBox";
            this.SumGameBox.ReadOnly = true;
            this.SumGameBox.Size = new System.Drawing.Size(125, 22);
            this.SumGameBox.TabIndex = 18;
            // 
            // GameSumLabel
            // 
            this.GameSumLabel.AutoSize = true;
            this.GameSumLabel.Location = new System.Drawing.Point(283, 399);
            this.GameSumLabel.Name = "GameSumLabel";
            this.GameSumLabel.Size = new System.Drawing.Size(104, 16);
            this.GameSumLabel.TabIndex = 17;
            this.GameSumLabel.Text = "Game-фигурки";
            // 
            // UpgradeButton
            // 
            this.UpgradeButton.Location = new System.Drawing.Point(603, 263);
            this.UpgradeButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.UpgradeButton.Name = "UpgradeButton";
            this.UpgradeButton.Size = new System.Drawing.Size(161, 37);
            this.UpgradeButton.TabIndex = 21;
            this.UpgradeButton.Text = "Улучшить фигурку";
            this.UpgradeButton.UseVisualStyleBackColor = true;
            this.UpgradeButton.Click += new System.EventHandler(this.UpgradeButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(800, 447);
            this.Controls.Add(this.UpgradeButton);
            this.Controls.Add(this.SumGameBox);
            this.Controls.Add(this.GameSumLabel);
            this.Controls.Add(this.SumAnimeBox);
            this.Controls.Add(this.AnimeSumLabel);
            this.Controls.Add(this.SumDCBox);
            this.Controls.Add(this.DCSumLabel);
            this.Controls.Add(this.SumMarvelBox);
            this.Controls.Add(this.MarvelSumLabel);
            this.Controls.Add(this.SumAllBox);
            this.Controls.Add(this.SumCollection);
            this.Controls.Add(this.SortLabel);
            this.Controls.Add(this.SortBox);
            this.Controls.Add(this.ChangeButton);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.createButton);
            this.Controls.Add(this.listFigure);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainForm";
            this.Text = "mainForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ListView listFigure;
        private Button createButton;
        private Button DeleteButton;
        private Button ChangeButton;
        private ColumnHeader IdColumn;
        private ColumnHeader NameColumn;
        private ColumnHeader UniverseColumn;
        private ColumnHeader SeriesColumn;
        private ColumnHeader CharacterColumn;
        private ColumnHeader PriceColumn;
        private ComboBox SortBox;
        private Label SortLabel;
        private Label SumCollection;
        private TextBox SumAllBox;
        private TextBox SumMarvelBox;
        private Label MarvelSumLabel;
        private TextBox SumDCBox;
        private Label DCSumLabel;
        private TextBox SumAnimeBox;
        private Label AnimeSumLabel;
        private TextBox SumGameBox;
        private Label GameSumLabel;
        private Button UpgradeButton;
    }
}
