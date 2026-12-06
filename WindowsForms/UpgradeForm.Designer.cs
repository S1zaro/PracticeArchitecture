using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms
{
    partial class UpgradeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ListUpgradeFigure = new System.Windows.Forms.ListView();
            this.IdColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NameColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UniverseColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SeriesColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CharacterColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.PriceColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CoefBox = new System.Windows.Forms.NumericUpDown();
            this.UpgradeButton = new System.Windows.Forms.Button();
            this.CoefLabel = new System.Windows.Forms.Label();
            this.PriceUpBox = new System.Windows.Forms.TextBox();
            this.ChanceBar = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.CoefBox)).BeginInit();
            this.SuspendLayout();
            // 
            // ListUpgradeFigure
            // 
            this.ListUpgradeFigure.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.ListUpgradeFigure.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.IdColumn,
            this.NameColumn,
            this.UniverseColumn,
            this.SeriesColumn,
            this.CharacterColumn,
            this.PriceColumn});
            this.ListUpgradeFigure.FullRowSelect = true;
            this.ListUpgradeFigure.HideSelection = false;
            this.ListUpgradeFigure.Location = new System.Drawing.Point(49, 80);
            this.ListUpgradeFigure.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ListUpgradeFigure.Name = "ListUpgradeFigure";
            this.ListUpgradeFigure.Size = new System.Drawing.Size(549, 252);
            this.ListUpgradeFigure.TabIndex = 1;
            this.ListUpgradeFigure.UseCompatibleStateImageBehavior = false;
            this.ListUpgradeFigure.View = System.Windows.Forms.View.Details;
            this.ListUpgradeFigure.SelectedIndexChanged += new System.EventHandler(this.ListUpgradeFigure_SelectedIndexChanged);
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
            this.NameColumn.Width = 125;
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
            this.CharacterColumn.Width = 100;
            // 
            // PriceColumn
            // 
            this.PriceColumn.Text = "Цена";
            this.PriceColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.PriceColumn.Width = 65;
            // 
            // CoefBox
            // 
            this.CoefBox.DecimalPlaces = 1;
            this.CoefBox.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.CoefBox.Location = new System.Drawing.Point(240, 358);
            this.CoefBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CoefBox.Maximum = new decimal(new int[] {
            25,
            0,
            0,
            65536});
            this.CoefBox.Minimum = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            this.CoefBox.Name = "CoefBox";
            this.CoefBox.Size = new System.Drawing.Size(150, 22);
            this.CoefBox.TabIndex = 2;
            this.CoefBox.Value = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            this.CoefBox.ValueChanged += new System.EventHandler(this.CoefBox_ValueChanged);
            // 
            // UpgradeButton
            // 
            this.UpgradeButton.Location = new System.Drawing.Point(253, 416);
            this.UpgradeButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.UpgradeButton.Name = "UpgradeButton";
            this.UpgradeButton.Size = new System.Drawing.Size(123, 24);
            this.UpgradeButton.TabIndex = 3;
            this.UpgradeButton.Text = "Улучшить";
            this.UpgradeButton.UseVisualStyleBackColor = true;
            this.UpgradeButton.Click += new System.EventHandler(this.UpgradeButton_Click);
            // 
            // CoefLabel
            // 
            this.CoefLabel.AutoSize = true;
            this.CoefLabel.Location = new System.Drawing.Point(240, 340);
            this.CoefLabel.Name = "CoefLabel";
            this.CoefLabel.Size = new System.Drawing.Size(84, 16);
            this.CoefLabel.TabIndex = 4;
            this.CoefLabel.Text = "Множитель:";
            // 
            // PriceUpBox
            // 
            this.PriceUpBox.Location = new System.Drawing.Point(229, 390);
            this.PriceUpBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PriceUpBox.Name = "PriceUpBox";
            this.PriceUpBox.ReadOnly = true;
            this.PriceUpBox.Size = new System.Drawing.Size(176, 22);
            this.PriceUpBox.TabIndex = 5;
            // 
            // ChanceBar
            // 
            this.ChanceBar.Location = new System.Drawing.Point(82, 30);
            this.ChanceBar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ChanceBar.Name = "ChanceBar";
            this.ChanceBar.Size = new System.Drawing.Size(483, 24);
            this.ChanceBar.Step = 1;
            this.ChanceBar.TabIndex = 6;
            // 
            // UpgradeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(643, 457);
            this.Controls.Add(this.ChanceBar);
            this.Controls.Add(this.PriceUpBox);
            this.Controls.Add(this.CoefLabel);
            this.Controls.Add(this.UpgradeButton);
            this.Controls.Add(this.CoefBox);
            this.Controls.Add(this.ListUpgradeFigure);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "UpgradeForm";
            this.Text = "UpgradeForm";
            ((System.ComponentModel.ISupportInitialize)(this.CoefBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ListView ListUpgradeFigure;
        private ColumnHeader IdColumn;
        private ColumnHeader NameColumn;
        private ColumnHeader UniverseColumn;
        private ColumnHeader SeriesColumn;
        private ColumnHeader CharacterColumn;
        private ColumnHeader PriceColumn;
        private NumericUpDown CoefBox;
        private Button UpgradeButton;
        private Label CoefLabel;
        private TextBox PriceUpBox;
        private ProgressBar ChanceBar;
    }
}