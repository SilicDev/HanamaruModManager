namespace HanamaruModManager
{
    partial class AddModDialog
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
            createModBox = new CheckBox();
            folderBox = new CheckBox();
            archiveBox = new CheckBox();
            urlBox = new CheckBox();
            okButton = new Button();
            SuspendLayout();
            // 
            // createModBox
            // 
            createModBox.AutoCheck = false;
            createModBox.AutoSize = true;
            createModBox.Location = new Point(58, 35);
            createModBox.Margin = new Padding(4, 3, 4, 3);
            createModBox.Name = "createModBox";
            createModBox.Size = new Size(97, 19);
            createModBox.TabIndex = 0;
            createModBox.Text = "Create a mod";
            createModBox.UseVisualStyleBackColor = true;
            createModBox.CheckedChanged += createModBox_CheckedChanged;
            createModBox.Click += createModBox_Click;
            // 
            // folderBox
            // 
            folderBox.AutoCheck = false;
            folderBox.AutoSize = true;
            folderBox.Location = new Point(58, 61);
            folderBox.Margin = new Padding(4, 3, 4, 3);
            folderBox.Name = "folderBox";
            folderBox.Size = new Size(139, 19);
            folderBox.TabIndex = 1;
            folderBox.Text = "Add mod from folder";
            folderBox.UseVisualStyleBackColor = true;
            folderBox.CheckedChanged += folderBox_CheckedChanged;
            folderBox.Click += folderBox_Click;
            // 
            // archiveBox
            // 
            archiveBox.AutoCheck = false;
            archiveBox.AutoSize = true;
            archiveBox.Checked = true;
            archiveBox.CheckState = CheckState.Checked;
            archiveBox.Location = new Point(58, 88);
            archiveBox.Margin = new Padding(4, 3, 4, 3);
            archiveBox.Name = "archiveBox";
            archiveBox.Size = new Size(172, 19);
            archiveBox.TabIndex = 2;
            archiveBox.Text = "Add mod from archive (zip)";
            archiveBox.UseVisualStyleBackColor = true;
            archiveBox.CheckedChanged += archiveBox_CheckedChanged;
            archiveBox.Click += archiveBox_Click;
            // 
            // urlBox
            // 
            urlBox.AutoCheck = false;
            urlBox.AutoSize = true;
            urlBox.Location = new Point(58, 114);
            urlBox.Margin = new Padding(4, 3, 4, 3);
            urlBox.Name = "urlBox";
            urlBox.Size = new Size(122, 19);
            urlBox.TabIndex = 3;
            urlBox.Text = "Add mod from url";
            urlBox.UseVisualStyleBackColor = true;
            urlBox.CheckedChanged += urlBox_CheckedChanged;
            urlBox.Click += urlBox_Click;
            // 
            // okButton
            // 
            okButton.Location = new Point(121, 145);
            okButton.Margin = new Padding(4, 3, 4, 3);
            okButton.Name = "okButton";
            okButton.Size = new Size(88, 27);
            okButton.TabIndex = 4;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // AddModDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(331, 186);
            Controls.Add(okButton);
            Controls.Add(urlBox);
            Controls.Add(archiveBox);
            Controls.Add(folderBox);
            Controls.Add(createModBox);
            Margin = new Padding(4, 3, 4, 3);
            Name = "AddModDialog";
            Text = "Add Mod";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox createModBox;
        private System.Windows.Forms.CheckBox folderBox;
        private System.Windows.Forms.CheckBox archiveBox;
        private System.Windows.Forms.CheckBox urlBox;
        private System.Windows.Forms.Button okButton;
    }
}