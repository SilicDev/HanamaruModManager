namespace HanamaruModManager
{
    partial class AboutDialog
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
            versionLabel = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 10);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(145, 13);
            label1.TabIndex = 0;
            label1.Text = "Hanamaru Mod Manager";
            // 
            // versionLabel
            // 
            versionLabel.AutoSize = true;
            versionLabel.Location = new Point(15, 25);
            versionLabel.Margin = new Padding(4, 0, 4, 0);
            versionLabel.Name = "versionLabel";
            versionLabel.Size = new Size(81, 15);
            versionLabel.TabIndex = 1;
            versionLabel.Text = "Version 0.0.0.0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 40);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(91, 15);
            label2.TabIndex = 2;
            label2.Text = "Author: SilicDev";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(15, 72);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(100, 13);
            label3.TabIndex = 3;
            label3.Text = "Why Hanamaru?";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 87);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.MaximumSize = new Size(408, 115);
            label4.Name = "label4";
            label4.Size = new Size(367, 30);
            label4.TabIndex = 4;
            label4.Text = "Idk, I don't really know Love Live but the idea of the girl terrible with technology managing your game install seemed hilarious.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(15, 133);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(138, 13);
            label5.TabIndex = 5;
            label5.Text = "Hey this looks familiar?";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 146);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.MaximumSize = new Size(382, 115);
            label6.Name = "label6";
            label6.Size = new Size(373, 30);
            label6.TabIndex = 6;
            label6.Text = "Correct! The design of this is heavily inspired by the SAModLoader as it's the mod loader I personally have used the most.";
            // 
            // AboutDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 233);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(versionLabel);
            Controls.Add(label1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "AboutDialog";
            Text = "AboutDialog";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label versionLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}