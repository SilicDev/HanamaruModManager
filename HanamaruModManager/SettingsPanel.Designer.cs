namespace HanamaruModManager
{
    partial class SettingsPanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            folderBrowser = new FolderBrowserDialog();
            label2 = new Label();
            gameDirectoryTextBox = new TextBox();
            gameDirectoryButton = new Button();
            panel1 = new Panel();
            openDirectoryButton = new Button();
            gamehealthButton = new Button();
            uninstallButton = new Button();
            modLoaderToggle = new Button();
            label4 = new Label();
            modUpdateToggle = new CheckBox();
            panel2 = new Panel();
            modmanagerUpdateToggle = new CheckBox();
            updateButton = new Button();
            modloaderUpdateToggle = new CheckBox();
            aboutButton = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 5);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 1;
            label1.Text = "Game Settings";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(4, 8);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 0;
            label2.Text = "Game Directory:";
            // 
            // gameDirectoryTextBox
            // 
            gameDirectoryTextBox.Location = new Point(111, 5);
            gameDirectoryTextBox.Margin = new Padding(4, 3, 4, 3);
            gameDirectoryTextBox.Name = "gameDirectoryTextBox";
            gameDirectoryTextBox.Size = new Size(276, 23);
            gameDirectoryTextBox.TabIndex = 1;
            // 
            // gameDirectoryButton
            // 
            gameDirectoryButton.Location = new Point(391, 2);
            gameDirectoryButton.Margin = new Padding(4, 3, 4, 3);
            gameDirectoryButton.Name = "gameDirectoryButton";
            gameDirectoryButton.Size = new Size(30, 27);
            gameDirectoryButton.TabIndex = 2;
            gameDirectoryButton.Text = "...";
            gameDirectoryButton.UseVisualStyleBackColor = true;
            gameDirectoryButton.Click += gameDirectoryButton_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(openDirectoryButton);
            panel1.Controls.Add(gamehealthButton);
            panel1.Controls.Add(uninstallButton);
            panel1.Controls.Add(modLoaderToggle);
            panel1.Controls.Add(gameDirectoryButton);
            panel1.Controls.Add(gameDirectoryTextBox);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(4, 23);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(424, 115);
            panel1.TabIndex = 0;
            // 
            // openDirectoryButton
            // 
            openDirectoryButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            openDirectoryButton.Location = new Point(273, 57);
            openDirectoryButton.Margin = new Padding(4, 3, 4, 3);
            openDirectoryButton.Name = "openDirectoryButton";
            openDirectoryButton.Size = new Size(146, 27);
            openDirectoryButton.TabIndex = 6;
            openDirectoryButton.Text = "Open Game Directory";
            openDirectoryButton.UseVisualStyleBackColor = true;
            openDirectoryButton.Click += openDirectoryButton_Click;
            // 
            // gamehealthButton
            // 
            gamehealthButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            gamehealthButton.Location = new Point(273, 83);
            gamehealthButton.Margin = new Padding(4, 3, 4, 3);
            gamehealthButton.Name = "gamehealthButton";
            gamehealthButton.Size = new Size(146, 27);
            gamehealthButton.TabIndex = 5;
            gamehealthButton.Text = "Check Game Health";
            gamehealthButton.UseVisualStyleBackColor = true;
            gamehealthButton.Click += gamehealthButton_Click;
            // 
            // uninstallButton
            // 
            uninstallButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            uninstallButton.Location = new Point(2, 83);
            uninstallButton.Margin = new Padding(4, 3, 4, 3);
            uninstallButton.Name = "uninstallButton";
            uninstallButton.Size = new Size(146, 27);
            uninstallButton.TabIndex = 4;
            uninstallButton.Text = "Uninstall Modloader";
            uninstallButton.UseVisualStyleBackColor = true;
            uninstallButton.Click += uninstallButton_Click;
            // 
            // modLoaderToggle
            // 
            modLoaderToggle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            modLoaderToggle.AutoSize = true;
            modLoaderToggle.Location = new Point(2, 54);
            modLoaderToggle.Margin = new Padding(4, 3, 4, 3);
            modLoaderToggle.Name = "modLoaderToggle";
            modLoaderToggle.Size = new Size(146, 29);
            modLoaderToggle.TabIndex = 3;
            modLoaderToggle.Text = "Disable Modloader";
            modLoaderToggle.UseVisualStyleBackColor = true;
            modLoaderToggle.Click += modLoaderToggle_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 144);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(90, 15);
            label4.TabIndex = 3;
            label4.Text = "Update Settings";
            // 
            // modUpdateToggle
            // 
            modUpdateToggle.AutoSize = true;
            modUpdateToggle.Location = new Point(8, 5);
            modUpdateToggle.Margin = new Padding(4, 3, 4, 3);
            modUpdateToggle.Name = "modUpdateToggle";
            modUpdateToggle.Size = new Size(150, 19);
            modUpdateToggle.TabIndex = 0;
            modUpdateToggle.Text = "Check for mod updates";
            modUpdateToggle.UseVisualStyleBackColor = true;
            modUpdateToggle.CheckedChanged += modUpdateToggle_CheckedChanged;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(modmanagerUpdateToggle);
            panel2.Controls.Add(updateButton);
            panel2.Controls.Add(modloaderUpdateToggle);
            panel2.Controls.Add(modUpdateToggle);
            panel2.Location = new Point(4, 164);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(424, 83);
            panel2.TabIndex = 4;
            // 
            // modmanagerUpdateToggle
            // 
            modmanagerUpdateToggle.AutoSize = true;
            modmanagerUpdateToggle.Location = new Point(8, 57);
            modmanagerUpdateToggle.Margin = new Padding(4, 3, 4, 3);
            modmanagerUpdateToggle.Name = "modmanagerUpdateToggle";
            modmanagerUpdateToggle.Size = new Size(200, 19);
            modmanagerUpdateToggle.TabIndex = 3;
            modmanagerUpdateToggle.Text = "Check for mod manager updates";
            modmanagerUpdateToggle.UseVisualStyleBackColor = true;
            modmanagerUpdateToggle.CheckedChanged += modmanagerUpdateToggle_CheckedChanged;
            // 
            // updateButton
            // 
            updateButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            updateButton.AutoSize = true;
            updateButton.Location = new Point(289, 5);
            updateButton.Margin = new Padding(4, 3, 4, 3);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(132, 29);
            updateButton.TabIndex = 2;
            updateButton.Text = "Check for updates";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // modloaderUpdateToggle
            // 
            modloaderUpdateToggle.AutoSize = true;
            modloaderUpdateToggle.Location = new Point(8, 32);
            modloaderUpdateToggle.Margin = new Padding(4, 3, 4, 3);
            modloaderUpdateToggle.Name = "modloaderUpdateToggle";
            modloaderUpdateToggle.Size = new Size(183, 19);
            modloaderUpdateToggle.TabIndex = 1;
            modloaderUpdateToggle.Text = "Check for modloader updates";
            modloaderUpdateToggle.UseVisualStyleBackColor = true;
            modloaderUpdateToggle.CheckedChanged += modloaderUpdateToggle_CheckedChanged;
            // 
            // aboutButton
            // 
            aboutButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            aboutButton.Location = new Point(4, 432);
            aboutButton.Margin = new Padding(4, 3, 4, 3);
            aboutButton.Name = "aboutButton";
            aboutButton.Size = new Size(88, 27);
            aboutButton.TabIndex = 5;
            aboutButton.Text = "About";
            aboutButton.UseVisualStyleBackColor = true;
            aboutButton.Click += aboutButton_Click;
            // 
            // SettingsPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            Controls.Add(aboutButton);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SettingsPanel";
            Size = new Size(432, 462);
            VisibleChanged += SettingsPanel_VisibleChanged;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowser;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox gameDirectoryTextBox;
        private System.Windows.Forms.Button gameDirectoryButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button modLoaderToggle;
        private System.Windows.Forms.Button gamehealthButton;
        private System.Windows.Forms.Button uninstallButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox modUpdateToggle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button updateButton;
        private System.Windows.Forms.CheckBox modloaderUpdateToggle;
        private System.Windows.Forms.Button aboutButton;
        private System.Windows.Forms.Button openDirectoryButton;
        private CheckBox modmanagerUpdateToggle;
    }
}
