namespace HanamaruModManager
{
    partial class GamePathSelect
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
            label1 = new Label();
            gamePathInput = new TextBox();
            fileDialogButton = new Button();
            confirmButton = new Button();
            folderBrowser = new FolderBrowserDialog();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 37);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(123, 15);
            label1.TabIndex = 0;
            label1.Text = "Select Game Directory";
            // 
            // gamePathInput
            // 
            gamePathInput.Location = new Point(14, 55);
            gamePathInput.Margin = new Padding(4, 3, 4, 3);
            gamePathInput.Name = "gamePathInput";
            gamePathInput.Size = new Size(377, 23);
            gamePathInput.TabIndex = 1;
            // 
            // fileDialogButton
            // 
            fileDialogButton.Location = new Point(399, 53);
            fileDialogButton.Margin = new Padding(4, 3, 4, 3);
            fileDialogButton.Name = "fileDialogButton";
            fileDialogButton.Size = new Size(31, 27);
            fileDialogButton.TabIndex = 2;
            fileDialogButton.Text = "...";
            fileDialogButton.UseVisualStyleBackColor = true;
            fileDialogButton.Click += fileDialogButton_Click;
            // 
            // confirmButton
            // 
            confirmButton.Location = new Point(175, 145);
            confirmButton.Margin = new Padding(4, 3, 4, 3);
            confirmButton.Name = "confirmButton";
            confirmButton.Size = new Size(117, 27);
            confirmButton.TabIndex = 3;
            confirmButton.Text = "Confirm";
            confirmButton.UseVisualStyleBackColor = true;
            confirmButton.Click += confirmButton_Click;
            // 
            // GamePathSelect
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 186);
            Controls.Add(confirmButton);
            Controls.Add(fileDialogButton);
            Controls.Add(gamePathInput);
            Controls.Add(label1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "GamePathSelect";
            Text = "Select Game Directory";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button fileDialogButton;
        private System.Windows.Forms.Button confirmButton;
        internal System.Windows.Forms.TextBox gamePathInput;
        private System.Windows.Forms.FolderBrowserDialog folderBrowser;
    }
}