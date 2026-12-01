namespace HanamaruModManager
{
    partial class MainWindow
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            tabControl1 = new TabControl();
            modsTab = new TabPage();
            toBottomButton = new Button();
            moveDownButton = new Button();
            moveUpButton = new Button();
            toTopButton = new Button();
            addModButton = new Button();
            configureButton = new Button();
            refreshButton = new Button();
            modList = new DataGridView();
            ModDirectory = new DataGridViewTextBoxColumn();
            WarningIcon = new DataGridViewImageColumn();
            EnabledColumn = new DataGridViewCheckBoxColumn();
            NameColumn = new DataGridViewTextBoxColumn();
            AuthorColumn = new DataGridViewTextBoxColumn();
            VersionColumn = new DataGridViewTextBoxColumn();
            gameOptionsTab = new TabPage();
            tabControl2 = new TabControl();
            optionsTab = new TabPage();
            debugConsoleToggle = new CheckBox();
            crashReportToggle = new CheckBox();
            debugFileToggle = new CheckBox();
            patchesTab = new TabPage();
            descriptionLabel = new Label();
            label3 = new Label();
            authorLabel = new Label();
            label2 = new Label();
            patchList = new CheckedListBox();
            label1 = new Label();
            settingsTab = new TabPage();
            settingsPanel1 = new SettingsPanel();
            saveButton = new Button();
            playButton = new Button();
            tabControl1.SuspendLayout();
            modsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)modList).BeginInit();
            gameOptionsTab.SuspendLayout();
            tabControl2.SuspendLayout();
            optionsTab.SuspendLayout();
            patchesTab.SuspendLayout();
            settingsTab.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(modsTab);
            tabControl1.Controls.Add(gameOptionsTab);
            tabControl1.Controls.Add(settingsTab);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(470, 491);
            tabControl1.TabIndex = 0;
            // 
            // modsTab
            // 
            modsTab.AutoScroll = true;
            modsTab.Controls.Add(toBottomButton);
            modsTab.Controls.Add(moveDownButton);
            modsTab.Controls.Add(moveUpButton);
            modsTab.Controls.Add(toTopButton);
            modsTab.Controls.Add(addModButton);
            modsTab.Controls.Add(configureButton);
            modsTab.Controls.Add(refreshButton);
            modsTab.Controls.Add(modList);
            modsTab.Location = new Point(4, 24);
            modsTab.Margin = new Padding(4, 3, 4, 3);
            modsTab.Name = "modsTab";
            modsTab.Padding = new Padding(4, 3, 4, 3);
            modsTab.Size = new Size(462, 463);
            modsTab.TabIndex = 0;
            modsTab.Text = "Mods";
            modsTab.UseVisualStyleBackColor = true;
            // 
            // toBottomButton
            // 
            toBottomButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            toBottomButton.Location = new Point(424, 93);
            toBottomButton.Name = "toBottomButton";
            toBottomButton.Size = new Size(25, 23);
            toBottomButton.TabIndex = 7;
            toBottomButton.Text = "▼";
            toBottomButton.UseVisualStyleBackColor = true;
            toBottomButton.Click += toBottomButton_Click;
            // 
            // moveDownButton
            // 
            moveDownButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            moveDownButton.Location = new Point(424, 64);
            moveDownButton.Name = "moveDownButton";
            moveDownButton.Size = new Size(25, 23);
            moveDownButton.TabIndex = 6;
            moveDownButton.Text = "▽";
            moveDownButton.UseVisualStyleBackColor = true;
            moveDownButton.Click += moveDownButton_Click;
            // 
            // moveUpButton
            // 
            moveUpButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            moveUpButton.Location = new Point(424, 35);
            moveUpButton.Name = "moveUpButton";
            moveUpButton.Size = new Size(25, 23);
            moveUpButton.TabIndex = 5;
            moveUpButton.Text = "△";
            moveUpButton.UseVisualStyleBackColor = true;
            moveUpButton.Click += moveUpButton_Click;
            // 
            // toTopButton
            // 
            toTopButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            toTopButton.Location = new Point(424, 6);
            toTopButton.Name = "toTopButton";
            toTopButton.Size = new Size(25, 23);
            toTopButton.TabIndex = 4;
            toTopButton.Text = "▲";
            toTopButton.UseVisualStyleBackColor = true;
            toTopButton.Click += toTopButton_Click;
            // 
            // addModButton
            // 
            addModButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            addModButton.Location = new Point(327, 427);
            addModButton.Margin = new Padding(4, 3, 4, 3);
            addModButton.Name = "addModButton";
            addModButton.Size = new Size(122, 27);
            addModButton.TabIndex = 3;
            addModButton.Text = "Add Mod";
            addModButton.UseVisualStyleBackColor = true;
            addModButton.Click += addModButton_Click;
            // 
            // configureButton
            // 
            configureButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            configureButton.Enabled = false;
            configureButton.Location = new Point(140, 427);
            configureButton.Margin = new Padding(4, 3, 4, 3);
            configureButton.Name = "configureButton";
            configureButton.Size = new Size(122, 27);
            configureButton.TabIndex = 2;
            configureButton.Text = "Configure Mod";
            configureButton.UseVisualStyleBackColor = true;
            configureButton.Click += configureButton_Click;
            // 
            // refreshButton
            // 
            refreshButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            refreshButton.Location = new Point(10, 427);
            refreshButton.Margin = new Padding(4, 3, 4, 3);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(122, 27);
            refreshButton.TabIndex = 1;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = true;
            refreshButton.Click += refreshButton_Click;
            // 
            // modList
            // 
            modList.AllowUserToAddRows = false;
            modList.AllowUserToDeleteRows = false;
            modList.AllowUserToResizeColumns = false;
            modList.AllowUserToResizeRows = false;
            modList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            modList.BackgroundColor = SystemColors.Control;
            modList.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            modList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            modList.Columns.AddRange(new DataGridViewColumn[] { ModDirectory, WarningIcon, EnabledColumn, NameColumn, AuthorColumn, VersionColumn });
            modList.EditMode = DataGridViewEditMode.EditProgrammatically;
            modList.Location = new Point(4, 3);
            modList.Margin = new Padding(4, 3, 4, 3);
            modList.MultiSelect = false;
            modList.Name = "modList";
            modList.RowHeadersVisible = false;
            modList.RowHeadersWidth = 30;
            modList.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            modList.ScrollBars = ScrollBars.Vertical;
            modList.ShowEditingIcon = false;
            modList.ShowRowErrors = false;
            modList.Size = new Size(413, 356);
            modList.TabIndex = 0;
            modList.CellMouseClick += modList_CellMouseClick;
            modList.CellMouseDoubleClick += modList_CellMouseClick;
            // 
            // ModDirectory
            // 
            ModDirectory.HeaderText = "";
            ModDirectory.Name = "ModDirectory";
            ModDirectory.ReadOnly = true;
            ModDirectory.Visible = false;
            // 
            // WarningIcon
            // 
            WarningIcon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            WarningIcon.FillWeight = 20F;
            WarningIcon.HeaderText = "";
            WarningIcon.Name = "WarningIcon";
            // 
            // EnabledColumn
            // 
            EnabledColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            EnabledColumn.FillWeight = 20F;
            EnabledColumn.HeaderText = "";
            EnabledColumn.Name = "EnabledColumn";
            EnabledColumn.Resizable = DataGridViewTriState.False;
            // 
            // NameColumn
            // 
            NameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.TopCenter;
            NameColumn.DefaultCellStyle = dataGridViewCellStyle1;
            NameColumn.HeaderText = "Name";
            NameColumn.Name = "NameColumn";
            NameColumn.ReadOnly = true;
            NameColumn.Resizable = DataGridViewTriState.False;
            // 
            // AuthorColumn
            // 
            AuthorColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            AuthorColumn.FillWeight = 50F;
            AuthorColumn.HeaderText = "Author";
            AuthorColumn.Name = "AuthorColumn";
            AuthorColumn.ReadOnly = true;
            AuthorColumn.Resizable = DataGridViewTriState.False;
            // 
            // VersionColumn
            // 
            VersionColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            VersionColumn.FillWeight = 50F;
            VersionColumn.HeaderText = "Version";
            VersionColumn.Name = "VersionColumn";
            VersionColumn.ReadOnly = true;
            VersionColumn.Resizable = DataGridViewTriState.False;
            // 
            // gameOptionsTab
            // 
            gameOptionsTab.AutoScroll = true;
            gameOptionsTab.Controls.Add(tabControl2);
            gameOptionsTab.Location = new Point(4, 24);
            gameOptionsTab.Margin = new Padding(4, 3, 4, 3);
            gameOptionsTab.Name = "gameOptionsTab";
            gameOptionsTab.Size = new Size(462, 463);
            gameOptionsTab.TabIndex = 3;
            gameOptionsTab.Text = "Game Options";
            gameOptionsTab.UseVisualStyleBackColor = true;
            // 
            // tabControl2
            // 
            tabControl2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl2.Controls.Add(optionsTab);
            tabControl2.Controls.Add(patchesTab);
            tabControl2.Location = new Point(4, 0);
            tabControl2.Margin = new Padding(4, 3, 4, 3);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new Size(454, 463);
            tabControl2.TabIndex = 3;
            // 
            // optionsTab
            // 
            optionsTab.Controls.Add(debugConsoleToggle);
            optionsTab.Controls.Add(crashReportToggle);
            optionsTab.Controls.Add(debugFileToggle);
            optionsTab.Location = new Point(4, 24);
            optionsTab.Margin = new Padding(4, 3, 4, 3);
            optionsTab.Name = "optionsTab";
            optionsTab.Padding = new Padding(4, 3, 4, 3);
            optionsTab.Size = new Size(446, 435);
            optionsTab.TabIndex = 0;
            optionsTab.Text = "Options";
            optionsTab.UseVisualStyleBackColor = true;
            // 
            // debugConsoleToggle
            // 
            debugConsoleToggle.AutoSize = true;
            debugConsoleToggle.Checked = true;
            debugConsoleToggle.CheckState = CheckState.Checked;
            debugConsoleToggle.Location = new Point(7, 7);
            debugConsoleToggle.Margin = new Padding(4, 3, 4, 3);
            debugConsoleToggle.Name = "debugConsoleToggle";
            debugConsoleToggle.Size = new Size(144, 19);
            debugConsoleToggle.TabIndex = 0;
            debugConsoleToggle.Text = "Debug Log to Console";
            debugConsoleToggle.UseVisualStyleBackColor = true;
            debugConsoleToggle.CheckedChanged += debugConsoleToggle_CheckedChanged;
            // 
            // crashReportToggle
            // 
            crashReportToggle.AutoSize = true;
            crashReportToggle.Checked = true;
            crashReportToggle.CheckState = CheckState.Checked;
            crashReportToggle.Location = new Point(7, 33);
            crashReportToggle.Margin = new Padding(4, 3, 4, 3);
            crashReportToggle.Name = "crashReportToggle";
            crashReportToggle.Size = new Size(136, 19);
            crashReportToggle.TabIndex = 2;
            crashReportToggle.Text = "Create Crash Reports";
            crashReportToggle.UseVisualStyleBackColor = true;
            crashReportToggle.CheckedChanged += crashReportToggle_CheckedChanged;
            // 
            // debugFileToggle
            // 
            debugFileToggle.AutoSize = true;
            debugFileToggle.Checked = true;
            debugFileToggle.CheckState = CheckState.Checked;
            debugFileToggle.Location = new Point(219, 7);
            debugFileToggle.Margin = new Padding(4, 3, 4, 3);
            debugFileToggle.Name = "debugFileToggle";
            debugFileToggle.Size = new Size(119, 19);
            debugFileToggle.TabIndex = 1;
            debugFileToggle.Text = "Debug Log to File";
            debugFileToggle.UseVisualStyleBackColor = true;
            debugFileToggle.CheckedChanged += debugFileToggle_CheckedChanged;
            // 
            // patchesTab
            // 
            patchesTab.Controls.Add(descriptionLabel);
            patchesTab.Controls.Add(label3);
            patchesTab.Controls.Add(authorLabel);
            patchesTab.Controls.Add(label2);
            patchesTab.Controls.Add(patchList);
            patchesTab.Controls.Add(label1);
            patchesTab.Location = new Point(4, 24);
            patchesTab.Margin = new Padding(4, 3, 4, 3);
            patchesTab.Name = "patchesTab";
            patchesTab.Padding = new Padding(4, 3, 4, 3);
            patchesTab.Size = new Size(446, 435);
            patchesTab.TabIndex = 1;
            patchesTab.Text = "Patches";
            patchesTab.UseVisualStyleBackColor = true;
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new Point(266, 77);
            descriptionLabel.Margin = new Padding(4, 0, 4, 0);
            descriptionLabel.MaximumSize = new Size(175, 0);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(0, 15);
            descriptionLabel.TabIndex = 5;
            descriptionLabel.UseMnemonic = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(266, 58);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(79, 13);
            label3.TabIndex = 4;
            label3.Text = "Description: ";
            // 
            // authorLabel
            // 
            authorLabel.AutoSize = true;
            authorLabel.Location = new Point(332, 43);
            authorLabel.Margin = new Padding(4, 0, 4, 0);
            authorLabel.Name = "authorLabel";
            authorLabel.Size = new Size(0, 15);
            authorLabel.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(266, 43);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(48, 13);
            label2.TabIndex = 2;
            label2.Text = "Author:";
            // 
            // patchList
            // 
            patchList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            patchList.FormattingEnabled = true;
            patchList.Location = new Point(7, 9);
            patchList.Margin = new Padding(4, 3, 4, 3);
            patchList.Name = "patchList";
            patchList.Size = new Size(249, 346);
            patchList.TabIndex = 1;
            patchList.ItemCheck += patchList_ItemCheck;
            patchList.MouseMove += patchList_MouseMove;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(264, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(72, 25);
            label1.TabIndex = 0;
            label1.Text = "Patch";
            // 
            // settingsTab
            // 
            settingsTab.AutoScroll = true;
            settingsTab.Controls.Add(settingsPanel1);
            settingsTab.Location = new Point(4, 24);
            settingsTab.Margin = new Padding(4, 3, 4, 3);
            settingsTab.Name = "settingsTab";
            settingsTab.Size = new Size(462, 463);
            settingsTab.TabIndex = 2;
            settingsTab.Text = "Settings";
            settingsTab.UseVisualStyleBackColor = true;
            // 
            // settingsPanel1
            // 
            settingsPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            settingsPanel1.AutoScroll = true;
            settingsPanel1.AutoSize = true;
            settingsPanel1.Location = new Point(1, 3);
            settingsPanel1.Margin = new Padding(4, 3, 4, 3);
            settingsPanel1.Name = "settingsPanel1";
            settingsPanel1.Size = new Size(458, 464);
            settingsPanel1.TabIndex = 0;
            // 
            // saveButton
            // 
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            saveButton.Location = new Point(14, 513);
            saveButton.Margin = new Padding(4, 3, 4, 3);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(175, 35);
            saveButton.TabIndex = 1;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // playButton
            // 
            playButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            playButton.Location = new Point(295, 513);
            playButton.Margin = new Padding(4, 3, 4, 3);
            playButton.Name = "playButton";
            playButton.Size = new Size(175, 35);
            playButton.TabIndex = 2;
            playButton.Text = "Save && Play";
            playButton.UseVisualStyleBackColor = true;
            playButton.Click += playButton_Click;
            // 
            // MainWindow
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 561);
            Controls.Add(playButton);
            Controls.Add(saveButton);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            Name = "MainWindow";
            Text = "Hanamaru Mod Manager";
            FormClosed += MainWindow_FormClosed;
            Shown += MainWindow_Shown;
            DragDrop += MainWindow_DragDrop;
            DragEnter += MainWindow_DragEnter;
            tabControl1.ResumeLayout(false);
            modsTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)modList).EndInit();
            gameOptionsTab.ResumeLayout(false);
            tabControl2.ResumeLayout(false);
            optionsTab.ResumeLayout(false);
            optionsTab.PerformLayout();
            patchesTab.ResumeLayout(false);
            patchesTab.PerformLayout();
            settingsTab.ResumeLayout(false);
            settingsTab.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage modsTab;
        private System.Windows.Forms.TabPage settingsTab;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button playButton;
        private System.Windows.Forms.TabPage gameOptionsTab;
        private System.Windows.Forms.CheckBox debugFileToggle;
        private System.Windows.Forms.CheckBox debugConsoleToggle;
        private System.Windows.Forms.CheckBox crashReportToggle;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage optionsTab;
        private System.Windows.Forms.TabPage patchesTab;
        private System.Windows.Forms.CheckedListBox patchList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label authorLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView modList;
        private System.Windows.Forms.Button addModButton;
        private System.Windows.Forms.Button configureButton;
        private System.Windows.Forms.Button refreshButton;
        private SettingsPanel settingsPanel1;
        private Button toTopButton;
        private Button toBottomButton;
        private Button moveDownButton;
        private Button moveUpButton;
        private DataGridViewTextBoxColumn ModDirectory;
        private DataGridViewImageColumn WarningIcon;
        private DataGridViewCheckBoxColumn EnabledColumn;
        private DataGridViewTextBoxColumn NameColumn;
        private DataGridViewTextBoxColumn AuthorColumn;
        private DataGridViewTextBoxColumn VersionColumn;
    }
}

