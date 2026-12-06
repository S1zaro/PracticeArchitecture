using System.Drawing;
using System.Windows.Forms;

namespace WindowsForms
{
    partial class UpdateForm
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
            this.SaveButton = new System.Windows.Forms.Button();
            this.UniverseBox = new System.Windows.Forms.ComboBox();
            this.CharacterBox = new System.Windows.Forms.TextBox();
            this.SeriesBox = new System.Windows.Forms.TextBox();
            this.NameBox = new System.Windows.Forms.TextBox();
            this.SeriesLabel = new System.Windows.Forms.Label();
            this.CharacterLabel = new System.Windows.Forms.Label();
            this.UniverseLabel = new System.Windows.Forms.Label();
            this.NameLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // SaveButton
            // 
            this.SaveButton.Location = new System.Drawing.Point(215, 235);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(133, 23);
            this.SaveButton.TabIndex = 24;
            this.SaveButton.Text = " Сохранить";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // UniverseBox
            // 
            this.UniverseBox.FormattingEnabled = true;
            this.UniverseBox.Location = new System.Drawing.Point(283, 182);
            this.UniverseBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.UniverseBox.Name = "UniverseBox";
            this.UniverseBox.Size = new System.Drawing.Size(151, 24);
            this.UniverseBox.TabIndex = 23;
            // 
            // CharacterBox
            // 
            this.CharacterBox.Location = new System.Drawing.Point(296, 121);
            this.CharacterBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CharacterBox.Name = "CharacterBox";
            this.CharacterBox.Size = new System.Drawing.Size(125, 22);
            this.CharacterBox.TabIndex = 22;
            // 
            // SeriesBox
            // 
            this.SeriesBox.Location = new System.Drawing.Point(136, 182);
            this.SeriesBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SeriesBox.Name = "SeriesBox";
            this.SeriesBox.Size = new System.Drawing.Size(125, 22);
            this.SeriesBox.TabIndex = 20;
            // 
            // NameBox
            // 
            this.NameBox.Location = new System.Drawing.Point(136, 121);
            this.NameBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.NameBox.Name = "NameBox";
            this.NameBox.Size = new System.Drawing.Size(125, 22);
            this.NameBox.TabIndex = 19;
            // 
            // SeriesLabel
            // 
            this.SeriesLabel.AutoSize = true;
            this.SeriesLabel.Location = new System.Drawing.Point(171, 163);
            this.SeriesLabel.Name = "SeriesLabel";
            this.SeriesLabel.Size = new System.Drawing.Size(47, 16);
            this.SeriesLabel.TabIndex = 17;
            this.SeriesLabel.Text = "Серия";
            // 
            // CharacterLabel
            // 
            this.CharacterLabel.AutoSize = true;
            this.CharacterLabel.Location = new System.Drawing.Point(317, 92);
            this.CharacterLabel.Name = "CharacterLabel";
            this.CharacterLabel.Size = new System.Drawing.Size(73, 16);
            this.CharacterLabel.TabIndex = 16;
            this.CharacterLabel.Text = "Персонаж";
            // 
            // UniverseLabel
            // 
            this.UniverseLabel.AutoSize = true;
            this.UniverseLabel.Location = new System.Drawing.Point(315, 163);
            this.UniverseLabel.Name = "UniverseLabel";
            this.UniverseLabel.Size = new System.Drawing.Size(78, 16);
            this.UniverseLabel.TabIndex = 15;
            this.UniverseLabel.Text = "Вселенная";
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Location = new System.Drawing.Point(178, 92);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(33, 16);
            this.NameLabel.TabIndex = 14;
            this.NameLabel.Text = "Имя";
            // 
            // UpdateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(552, 385);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.UniverseBox);
            this.Controls.Add(this.CharacterBox);
            this.Controls.Add(this.SeriesBox);
            this.Controls.Add(this.NameBox);
            this.Controls.Add(this.SeriesLabel);
            this.Controls.Add(this.CharacterLabel);
            this.Controls.Add(this.UniverseLabel);
            this.Controls.Add(this.NameLabel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "UpdateForm";
            this.Text = "UpdateForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button SaveButton;
        private ComboBox UniverseBox;
        private TextBox CharacterBox;
        private TextBox SeriesBox;
        private TextBox NameBox;
        private Label SeriesLabel;
        private Label CharacterLabel;
        private Label UniverseLabel;
        private Label NameLabel;
    }
}