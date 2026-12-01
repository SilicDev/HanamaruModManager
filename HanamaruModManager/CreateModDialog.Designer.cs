namespace HanamaruModManager
{
    partial class CreateModDialog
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
            components = new System.ComponentModel.Container();
            createButton = new Button();
            modNameLabel = new Label();
            modDescriptionLabel = new Label();
            modAuthorLabel = new Label();
            modIDLabel = new Label();
            modNameBox = new TextBox();
            modDescriptionBox = new TextBox();
            modAuthorBox = new TextBox();
            modIDBox = new TextBox();
            toolTip = new ToolTip(components);
            SuspendLayout();
            // 
            // createButton
            // 
            createButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            createButton.Location = new Point(297, 168);
            createButton.Name = "createButton";
            createButton.Size = new Size(75, 23);
            createButton.TabIndex = 0;
            createButton.Text = "Create";
            createButton.UseVisualStyleBackColor = true;
            createButton.Click += createButton_Click;
            // 
            // modNameLabel
            // 
            modNameLabel.AutoSize = true;
            modNameLabel.ForeColor = Color.IndianRed;
            modNameLabel.Location = new Point(12, 9);
            modNameLabel.MinimumSize = new Size(100, 20);
            modNameLabel.Name = "modNameLabel";
            modNameLabel.Size = new Size(100, 20);
            modNameLabel.TabIndex = 1;
            modNameLabel.Text = "Mod name:";
            // 
            // modDescriptionLabel
            // 
            modDescriptionLabel.AutoSize = true;
            modDescriptionLabel.Location = new Point(12, 98);
            modDescriptionLabel.MinimumSize = new Size(100, 20);
            modDescriptionLabel.Name = "modDescriptionLabel";
            modDescriptionLabel.Size = new Size(100, 20);
            modDescriptionLabel.TabIndex = 2;
            modDescriptionLabel.Text = "Mod description:";
            // 
            // modAuthorLabel
            // 
            modAuthorLabel.AutoSize = true;
            modAuthorLabel.ForeColor = Color.IndianRed;
            modAuthorLabel.Location = new Point(12, 40);
            modAuthorLabel.MinimumSize = new Size(100, 20);
            modAuthorLabel.Name = "modAuthorLabel";
            modAuthorLabel.Size = new Size(100, 20);
            modAuthorLabel.TabIndex = 3;
            modAuthorLabel.Text = "Mod author:";
            // 
            // modIDLabel
            // 
            modIDLabel.AutoSize = true;
            modIDLabel.Location = new Point(12, 69);
            modIDLabel.MinimumSize = new Size(100, 20);
            modIDLabel.Name = "modIDLabel";
            modIDLabel.Size = new Size(100, 20);
            modIDLabel.TabIndex = 4;
            modIDLabel.Text = "Mod ID:";
            // 
            // modNameBox
            // 
            modNameBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            modNameBox.Location = new Point(118, 6);
            modNameBox.Name = "modNameBox";
            modNameBox.Size = new Size(254, 23);
            modNameBox.TabIndex = 5;
            modNameBox.TextChanged += modNameBox_TextChanged;
            // 
            // modDescriptionBox
            // 
            modDescriptionBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            modDescriptionBox.Location = new Point(118, 95);
            modDescriptionBox.Multiline = true;
            modDescriptionBox.Name = "modDescriptionBox";
            modDescriptionBox.Size = new Size(254, 69);
            modDescriptionBox.TabIndex = 6;
            modDescriptionBox.TextChanged += modDescriptionBox_TextChanged;
            // 
            // modAuthorBox
            // 
            modAuthorBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            modAuthorBox.Location = new Point(118, 37);
            modAuthorBox.Name = "modAuthorBox";
            modAuthorBox.Size = new Size(254, 23);
            modAuthorBox.TabIndex = 7;
            modAuthorBox.TextChanged += modAuthorBox_TextChanged;
            // 
            // modIDBox
            // 
            modIDBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            modIDBox.Location = new Point(118, 66);
            modIDBox.Name = "modIDBox";
            modIDBox.Size = new Size(254, 23);
            modIDBox.TabIndex = 8;
            modIDBox.TextChanged += modIDBox_TextChanged;
            // 
            // CreateModDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 203);
            Controls.Add(modIDBox);
            Controls.Add(modAuthorBox);
            Controls.Add(modDescriptionBox);
            Controls.Add(modNameBox);
            Controls.Add(modIDLabel);
            Controls.Add(modAuthorLabel);
            Controls.Add(modDescriptionLabel);
            Controls.Add(modNameLabel);
            Controls.Add(createButton);
            Name = "CreateModDialog";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Create a mod";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button createButton;
        private Label modNameLabel;
        private Label modDescriptionLabel;
        private Label modAuthorLabel;
        private Label modIDLabel;
        private TextBox modNameBox;
        private TextBox modDescriptionBox;
        private TextBox modAuthorBox;
        private TextBox modIDBox;
        private ToolTip toolTip;
    }
}