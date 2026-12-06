using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms
{
    partial class AddForm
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
            this.NameLabel = new System.Windows.Forms.Label();
            this.UniverseLabel = new System.Windows.Forms.Label();
            this.CharacterLabel = new System.Windows.Forms.Label();
            this.SeriesLabel = new System.Windows.Forms.Label();
            this.NameBox = new System.Windows.Forms.TextBox();
            this.SeriesBox = new System.Windows.Forms.TextBox();
            this.CharacterBox = new System.Windows.Forms.TextBox();
            this.UniverseBox = new System.Windows.Forms.ComboBox();
            this.CreateButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Location = new System.Drawing.Point(167, 88);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(33, 16);
            this.NameLabel.TabIndex = 0;
            this.NameLabel.Text = "Имя";
            // 
            // UniverseLabel
            // 
            this.UniverseLabel.AutoSize = true;
            this.UniverseLabel.Location = new System.Drawing.Point(306, 159);
            this.UniverseLabel.Name = "UniverseLabel";
            this.UniverseLabel.Size = new System.Drawing.Size(78, 16);
            this.UniverseLabel.TabIndex = 1;
            this.UniverseLabel.Text = "Вселенная";
            // 
            // CharacterLabel
            // 
            this.CharacterLabel.AutoSize = true;
            this.CharacterLabel.Location = new System.Drawing.Point(306, 88);
            this.CharacterLabel.Name = "CharacterLabel";
            this.CharacterLabel.Size = new System.Drawing.Size(73, 16);
            this.CharacterLabel.TabIndex = 2;
            this.CharacterLabel.Text = "Персонаж";
            // 
            // SeriesLabel
            // 
            this.SeriesLabel.AutoSize = true;
            this.SeriesLabel.Location = new System.Drawing.Point(160, 159);
            this.SeriesLabel.Name = "SeriesLabel";
            this.SeriesLabel.Size = new System.Drawing.Size(47, 16);
            this.SeriesLabel.TabIndex = 3;
            this.SeriesLabel.Text = "Серия";
            // 
            // NameBox
            // 
            this.NameBox.Location = new System.Drawing.Point(125, 117);
            this.NameBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.NameBox.Name = "NameBox";
            this.NameBox.Size = new System.Drawing.Size(125, 22);
            this.NameBox.TabIndex = 6;
            // 
            // SeriesBox
            // 
            this.SeriesBox.Location = new System.Drawing.Point(125, 178);
            this.SeriesBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SeriesBox.Name = "SeriesBox";
            this.SeriesBox.Size = new System.Drawing.Size(125, 22);
            this.SeriesBox.TabIndex = 7;
            // 
            // CharacterBox
            // 
            this.CharacterBox.Location = new System.Drawing.Point(285, 117);
            this.CharacterBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CharacterBox.Name = "CharacterBox";
            this.CharacterBox.Size = new System.Drawing.Size(125, 22);
            this.CharacterBox.TabIndex = 11;
            // 
            // UniverseBox
            // 
            this.UniverseBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.UniverseBox.FormattingEnabled = true;
            this.UniverseBox.Location = new System.Drawing.Point(274, 178);
            this.UniverseBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.UniverseBox.Name = "UniverseBox";
            this.UniverseBox.Size = new System.Drawing.Size(151, 24);
            this.UniverseBox.TabIndex = 12;
            // 
            // CreateButton
            // 
            this.CreateButton.Location = new System.Drawing.Point(211, 230);
            this.CreateButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CreateButton.Name = "CreateButton";
            this.CreateButton.Size = new System.Drawing.Size(94, 23);
            this.CreateButton.TabIndex = 13;
            this.CreateButton.Text = "Создать";
            this.CreateButton.UseVisualStyleBackColor = true;
            this.CreateButton.Click += new System.EventHandler(this.CreateButton_Click);
            // 
            // AddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(546, 384);
            this.Controls.Add(this.CreateButton);
            this.Controls.Add(this.UniverseBox);
            this.Controls.Add(this.CharacterBox);
            this.Controls.Add(this.SeriesBox);
            this.Controls.Add(this.NameBox);
            this.Controls.Add(this.SeriesLabel);
            this.Controls.Add(this.CharacterLabel);
            this.Controls.Add(this.UniverseLabel);
            this.Controls.Add(this.NameLabel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AddForm";
            this.Text = "AddForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label NameLabel;
        private Label UniverseLabel;
        private Label CharacterLabel;
        private Label SeriesLabel;
        private TextBox NameBox;
        private TextBox SeriesBox;
        private TextBox CharacterBox;
        private ComboBox UniverseBox;
        private Button CreateButton;
    }
}