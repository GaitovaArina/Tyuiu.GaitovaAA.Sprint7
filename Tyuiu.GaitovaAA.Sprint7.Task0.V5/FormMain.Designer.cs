namespace Tyuiu.GaitovaAA.Sprint7.Project.V5
{
    partial class FormMain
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            menuStripMain_GAA = new MenuStrip();
            toolStripMenuItemFile_GAA = new ToolStripMenuItem();
            toolStripMenuItemHelp_GAA = new ToolStripMenuItem();
            toolStripMenuItemOpen_GAA = new ToolStripMenuItem();
            toolStripMenuItemSave_GAA = new ToolStripMenuItem();
            toolStripMenuItemExit_GAA = new ToolStripMenuItem();
            toolStripMenuItemGuide_GAA = new ToolStripMenuItem();
            toolStripMenuItemAbout_GAA = new ToolStripMenuItem();
            toolStripActions_GAA = new ToolStrip();
            toolStripButtonOpenFile_GAA = new ToolStripButton();
            toolStripButtonSaveFile_GAA = new ToolStripButton();
            toolStripButtonAddRow_GAA = new ToolStripButton();
            toolStripButtonDeleteRow_GAA = new ToolStripButton();
            toolStripButtonAbout_GAA = new ToolStripButton();
            toolStripButtonGuide_GAA = new ToolStripButton();
            splitContainerWorkspace_GAA = new SplitContainer();
            panelSearchFilter_GAA = new Panel();
            labelSearchPrompt_GAA = new Label();
            textBoxSearchQuery_GAA = new TextBox();
            buttonExecuteSearch_GAA = new Button();
            buttonResetFilter_GAA = new Button();
            labelSortPrompt_GAA = new Label();
            comboBoxSortColumn_GAA = new ComboBox();
            buttonSortAsc_GAA = new Button();
            buttonSortDesc_GAA = new Button();
            dataGridViewWholesale_GAA = new DataGridView();
            colProductCode_GAA = new DataGridViewTextBoxColumn();
            colProductName_GAA = new DataGridViewTextBoxColumn();
            colStockQuantity_GAA = new DataGridViewTextBoxColumn();
            colUnitPrice_GAA = new DataGridViewTextBoxColumn();
            colDescription_GAA = new DataGridViewTextBoxColumn();
            colSupplierInfo_GAA = new DataGridViewTextBoxColumn();
            colDeliveryDate_GAA = new DataGridViewTextBoxColumn();
            colDeliveryAmount_GAA = new DataGridViewTextBoxColumn();
            groupBoxStatistics_GAA = new GroupBox();
            textBoxOutputStats_GAA = new TextBox();
            groupBoxChart_GAA = new GroupBox();
            pictureBoxStockChart_GAA = new PictureBox();
            toolTipHelper_GAA = new ToolTip(components);
            menuStripMain_GAA.SuspendLayout();
            toolStripActions_GAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerWorkspace_GAA).BeginInit();
            splitContainerWorkspace_GAA.Panel1.SuspendLayout();
            splitContainerWorkspace_GAA.Panel2.SuspendLayout();
            splitContainerWorkspace_GAA.SuspendLayout();
            panelSearchFilter_GAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWholesale_GAA).BeginInit();
            groupBoxStatistics_GAA.SuspendLayout();
            groupBoxChart_GAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxStockChart_GAA).BeginInit();
            SuspendLayout();
            // 
            // menuStripMain_GAA
            // 
            menuStripMain_GAA.ImageScalingSize = new Size(20, 20);
            menuStripMain_GAA.Items.AddRange(new ToolStripItem[] { toolStripMenuItemFile_GAA, toolStripMenuItemHelp_GAA });
            menuStripMain_GAA.Location = new Point(0, 0);
            menuStripMain_GAA.Name = "menuStripMain_GAA";
            menuStripMain_GAA.Size = new Size(1182, 28);
            menuStripMain_GAA.TabIndex = 0;
            menuStripMain_GAA.Text = "menuStrip1";
            // 
            // toolStripMenuItemFile_GAA
            // 
            toolStripMenuItemFile_GAA.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemOpen_GAA, toolStripMenuItemSave_GAA, toolStripMenuItemExit_GAA });
            toolStripMenuItemFile_GAA.Name = "toolStripMenuItemFile_GAA";
            toolStripMenuItemFile_GAA.Size = new Size(59, 24);
            toolStripMenuItemFile_GAA.Text = "Файл";
            // 
            // toolStripMenuItemHelp_GAA
            // 
            toolStripMenuItemHelp_GAA.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemGuide_GAA, toolStripMenuItemAbout_GAA });
            toolStripMenuItemHelp_GAA.Name = "toolStripMenuItemHelp_GAA";
            toolStripMenuItemHelp_GAA.Size = new Size(81, 24);
            toolStripMenuItemHelp_GAA.Text = "Справка";
            // 
            // toolStripMenuItemOpen_GAA
            // 
            toolStripMenuItemOpen_GAA.Name = "toolStripMenuItemOpen_GAA";
            toolStripMenuItemOpen_GAA.Size = new Size(224, 26);
            toolStripMenuItemOpen_GAA.Text = "Открыть CSV";
            // 
            // toolStripMenuItemSave_GAA
            // 
            toolStripMenuItemSave_GAA.Name = "toolStripMenuItemSave_GAA";
            toolStripMenuItemSave_GAA.Size = new Size(224, 26);
            toolStripMenuItemSave_GAA.Text = "Сохранить CSV";
            // 
            // toolStripMenuItemExit_GAA
            // 
            toolStripMenuItemExit_GAA.Name = "toolStripMenuItemExit_GAA";
            toolStripMenuItemExit_GAA.Size = new Size(224, 26);
            toolStripMenuItemExit_GAA.Text = "Выход";
            // 
            // toolStripMenuItemGuide_GAA
            // 
            toolStripMenuItemGuide_GAA.Name = "toolStripMenuItemGuide_GAA";
            toolStripMenuItemGuide_GAA.Size = new Size(278, 26);
            toolStripMenuItemGuide_GAA.Text = "Руководство пользователя";
            // 
            // toolStripMenuItemAbout_GAA
            // 
            toolStripMenuItemAbout_GAA.Name = "toolStripMenuItemAbout_GAA";
            toolStripMenuItemAbout_GAA.Size = new Size(278, 26);
            toolStripMenuItemAbout_GAA.Text = "О программе";
            // 
            // toolStripActions_GAA
            // 
            toolStripActions_GAA.ImageScalingSize = new Size(20, 20);
            toolStripActions_GAA.Items.AddRange(new ToolStripItem[] { toolStripButtonOpenFile_GAA, toolStripButtonSaveFile_GAA, toolStripButtonAddRow_GAA, toolStripButtonDeleteRow_GAA, toolStripButtonAbout_GAA, toolStripButtonGuide_GAA });
            toolStripActions_GAA.Location = new Point(0, 28);
            toolStripActions_GAA.Name = "toolStripActions_GAA";
            toolStripActions_GAA.Size = new Size(1182, 27);
            toolStripActions_GAA.TabIndex = 1;
            toolStripActions_GAA.Text = "toolStrip1";
            // 
            // toolStripButtonOpenFile_GAA
            // 
            toolStripButtonOpenFile_GAA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonOpenFile_GAA.Image = Project.V5.Properties.Resources.папка;
            toolStripButtonOpenFile_GAA.ImageTransparentColor = Color.Magenta;
            toolStripButtonOpenFile_GAA.Name = "toolStripButtonOpenFile_GAA";
            toolStripButtonOpenFile_GAA.Size = new Size(29, 24);
            toolStripButtonOpenFile_GAA.Text = "Открыть";
            toolStripButtonOpenFile_GAA.ToolTipText = "Загрузить базу товаров из CSV";
            // 
            // toolStripButtonSaveFile_GAA
            // 
            toolStripButtonSaveFile_GAA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonSaveFile_GAA.Image = Project.V5.Properties.Resources.сохранить;
            toolStripButtonSaveFile_GAA.ImageTransparentColor = Color.Magenta;
            toolStripButtonSaveFile_GAA.Name = "toolStripButtonSaveFile_GAA";
            toolStripButtonSaveFile_GAA.Size = new Size(29, 24);
            toolStripButtonSaveFile_GAA.Text = "Сохранить";
            toolStripButtonSaveFile_GAA.ToolTipText = "Сохранить изменения в CSV";
            // 
            // toolStripButtonAddRow_GAA
            // 
            toolStripButtonAddRow_GAA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonAddRow_GAA.Image = Project.V5.Properties.Resources.добавить_товар;
            toolStripButtonAddRow_GAA.ImageTransparentColor = Color.Magenta;
            toolStripButtonAddRow_GAA.Name = "toolStripButtonAddRow_GAA";
            toolStripButtonAddRow_GAA.Size = new Size(29, 24);
            toolStripButtonAddRow_GAA.Text = "Добавить товар";
            toolStripButtonAddRow_GAA.ToolTipText = "Добавить новую строку";
            // 
            // toolStripButtonDeleteRow_GAA
            // 
            toolStripButtonDeleteRow_GAA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonDeleteRow_GAA.Image = Project.V5.Properties.Resources.удалить;
            toolStripButtonDeleteRow_GAA.ImageTransparentColor = Color.Magenta;
            toolStripButtonDeleteRow_GAA.Name = "toolStripButtonDeleteRow_GAA";
            toolStripButtonDeleteRow_GAA.Size = new Size(29, 24);
            toolStripButtonDeleteRow_GAA.Text = "Удалить";
            toolStripButtonDeleteRow_GAA.ToolTipText = "Удалить выбранную строку";
            // 
            // toolStripButtonAbout_GAA
            // 
            toolStripButtonAbout_GAA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonAbout_GAA.Image = Project.V5.Properties.Resources.инфо;
            toolStripButtonAbout_GAA.ImageTransparentColor = Color.Magenta;
            toolStripButtonAbout_GAA.Name = "toolStripButtonAbout_GAA";
            toolStripButtonAbout_GAA.Size = new Size(29, 24);
            toolStripButtonAbout_GAA.Text = "О программе";
            toolStripButtonAbout_GAA.ToolTipText = "Сведения о разработчике";
            // 
            // toolStripButtonGuide_GAA
            // 
            toolStripButtonGuide_GAA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonGuide_GAA.Image = Project.V5.Properties.Resources.инструкция;
            toolStripButtonGuide_GAA.ImageTransparentColor = Color.Magenta;
            toolStripButtonGuide_GAA.Name = "toolStripButtonGuide_GAA";
            toolStripButtonGuide_GAA.Size = new Size(29, 24);
            toolStripButtonGuide_GAA.Text = "Инструкция";
            toolStripButtonGuide_GAA.ToolTipText = "Краткое руководство пользователя";
            // 
            // splitContainerWorkspace_GAA
            // 
            splitContainerWorkspace_GAA.Dock = DockStyle.Fill;
            splitContainerWorkspace_GAA.Location = new Point(0, 55);
            splitContainerWorkspace_GAA.Name = "splitContainerWorkspace_GAA";
            // 
            // splitContainerWorkspace_GAA.Panel1
            // 
            splitContainerWorkspace_GAA.Panel1.Controls.Add(dataGridViewWholesale_GAA);
            splitContainerWorkspace_GAA.Panel1.Controls.Add(panelSearchFilter_GAA);
            // 
            // splitContainerWorkspace_GAA.Panel2
            // 
            splitContainerWorkspace_GAA.Panel2.Controls.Add(groupBoxChart_GAA);
            splitContainerWorkspace_GAA.Panel2.Controls.Add(groupBoxStatistics_GAA);
            splitContainerWorkspace_GAA.Size = new Size(1182, 548);
            splitContainerWorkspace_GAA.SplitterDistance = 800;
            splitContainerWorkspace_GAA.TabIndex = 2;
            // 
            // panelSearchFilter_GAA
            // 
            panelSearchFilter_GAA.Controls.Add(buttonSortDesc_GAA);
            panelSearchFilter_GAA.Controls.Add(buttonSortAsc_GAA);
            panelSearchFilter_GAA.Controls.Add(comboBoxSortColumn_GAA);
            panelSearchFilter_GAA.Controls.Add(labelSortPrompt_GAA);
            panelSearchFilter_GAA.Controls.Add(buttonResetFilter_GAA);
            panelSearchFilter_GAA.Controls.Add(buttonExecuteSearch_GAA);
            panelSearchFilter_GAA.Controls.Add(textBoxSearchQuery_GAA);
            panelSearchFilter_GAA.Controls.Add(labelSearchPrompt_GAA);
            panelSearchFilter_GAA.Dock = DockStyle.Top;
            panelSearchFilter_GAA.Location = new Point(0, 0);
            panelSearchFilter_GAA.Name = "panelSearchFilter_GAA";
            panelSearchFilter_GAA.Size = new Size(800, 45);
            panelSearchFilter_GAA.TabIndex = 0;
            // 
            // labelSearchPrompt_GAA
            // 
            labelSearchPrompt_GAA.AutoSize = true;
            labelSearchPrompt_GAA.Location = new Point(3, 12);
            labelSearchPrompt_GAA.Name = "labelSearchPrompt_GAA";
            labelSearchPrompt_GAA.Size = new Size(55, 20);
            labelSearchPrompt_GAA.TabIndex = 0;
            labelSearchPrompt_GAA.Text = "Поиск:";
            // 
            // textBoxSearchQuery_GAA
            // 
            textBoxSearchQuery_GAA.Location = new Point(64, 12);
            textBoxSearchQuery_GAA.Name = "textBoxSearchQuery_GAA";
            textBoxSearchQuery_GAA.Size = new Size(109, 27);
            textBoxSearchQuery_GAA.TabIndex = 1;
            // 
            // buttonExecuteSearch_GAA
            // 
            buttonExecuteSearch_GAA.BackColor = Color.FromArgb(214, 230, 242);
            buttonExecuteSearch_GAA.FlatStyle = FlatStyle.Flat;
            buttonExecuteSearch_GAA.Location = new Point(179, 4);
            buttonExecuteSearch_GAA.Name = "buttonExecuteSearch_GAA";
            buttonExecuteSearch_GAA.Size = new Size(63, 39);
            buttonExecuteSearch_GAA.TabIndex = 2;
            buttonExecuteSearch_GAA.Text = "Найти";
            toolTipHelper_GAA.SetToolTip(buttonExecuteSearch_GAA, "Найти товары по введённому ключевому слову во всех столбцах таблицы");
            buttonExecuteSearch_GAA.UseVisualStyleBackColor = false;
            // 
            // buttonResetFilter_GAA
            // 
            buttonResetFilter_GAA.BackColor = Color.FromArgb(234, 236, 239);
            buttonResetFilter_GAA.FlatStyle = FlatStyle.Flat;
            buttonResetFilter_GAA.Location = new Point(248, 4);
            buttonResetFilter_GAA.Name = "buttonResetFilter_GAA";
            buttonResetFilter_GAA.Size = new Size(65, 39);
            buttonResetFilter_GAA.TabIndex = 3;
            buttonResetFilter_GAA.Text = "Сброс";
            toolTipHelper_GAA.SetToolTip(buttonResetFilter_GAA, "Очистить строку поиска и вернуть полный список товаров");
            buttonResetFilter_GAA.UseVisualStyleBackColor = false;
            // 
            // labelSortPrompt_GAA
            // 
            labelSortPrompt_GAA.AutoSize = true;
            labelSortPrompt_GAA.Location = new Point(319, 12);
            labelSortPrompt_GAA.Name = "labelSortPrompt_GAA";
            labelSortPrompt_GAA.Size = new Size(95, 20);
            labelSortPrompt_GAA.TabIndex = 4;
            labelSortPrompt_GAA.Text = "Сортировка:";
            // 
            // comboBoxSortColumn_GAA
            // 
            comboBoxSortColumn_GAA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortColumn_GAA.FormattingEnabled = true;
            comboBoxSortColumn_GAA.Items.AddRange(new object[] { "Остаток на складе", "Цена за единицу", "Название товара" });
            comboBoxSortColumn_GAA.Location = new Point(420, 10);
            comboBoxSortColumn_GAA.Name = "comboBoxSortColumn_GAA";
            comboBoxSortColumn_GAA.Size = new Size(111, 28);
            comboBoxSortColumn_GAA.TabIndex = 5;
            // 
            // buttonSortAsc_GAA
            // 
            buttonSortAsc_GAA.BackColor = Color.FromArgb(222, 237, 230);
            buttonSortAsc_GAA.FlatStyle = FlatStyle.Flat;
            buttonSortAsc_GAA.Location = new Point(537, 3);
            buttonSortAsc_GAA.Name = "buttonSortAsc_GAA";
            buttonSortAsc_GAA.Size = new Size(96, 39);
            buttonSortAsc_GAA.TabIndex = 6;
            buttonSortAsc_GAA.Text = "▲ По возр.";
            toolTipHelper_GAA.SetToolTip(buttonSortAsc_GAA, "Отсортировать таблицу по выбранному критерию от меньшего к большему (А–Я)");
            buttonSortAsc_GAA.UseVisualStyleBackColor = false;
            // 
            // buttonSortDesc_GAA
            // 
            buttonSortDesc_GAA.BackColor = Color.FromArgb(222, 237, 230);
            buttonSortDesc_GAA.FlatStyle = FlatStyle.Flat;
            buttonSortDesc_GAA.Location = new Point(639, 4);
            buttonSortDesc_GAA.Name = "buttonSortDesc_GAA";
            buttonSortDesc_GAA.Size = new Size(107, 38);
            buttonSortDesc_GAA.TabIndex = 7;
            buttonSortDesc_GAA.Text = "▼ По убыв.";
            toolTipHelper_GAA.SetToolTip(buttonSortDesc_GAA, "• Отсортировать таблицу по выбранному критерию от большего к меньшему (Я–А)\n");
            buttonSortDesc_GAA.UseVisualStyleBackColor = false;
            // 
            // dataGridViewWholesale_GAA
            // 
            dataGridViewWholesale_GAA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewWholesale_GAA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewWholesale_GAA.Columns.AddRange(new DataGridViewColumn[] { colProductCode_GAA, colProductName_GAA, colStockQuantity_GAA, colUnitPrice_GAA, colDescription_GAA, colSupplierInfo_GAA, colDeliveryDate_GAA, colDeliveryAmount_GAA });
            dataGridViewWholesale_GAA.Dock = DockStyle.Fill;
            dataGridViewWholesale_GAA.Location = new Point(0, 45);
            dataGridViewWholesale_GAA.Name = "dataGridViewWholesale_GAA";
            dataGridViewWholesale_GAA.RowHeadersWidth = 51;
            dataGridViewWholesale_GAA.Size = new Size(800, 503);
            dataGridViewWholesale_GAA.TabIndex = 1;
            // 
            // colProductCode_GAA
            // 
            colProductCode_GAA.HeaderText = "Код товара";
            colProductCode_GAA.MinimumWidth = 6;
            colProductCode_GAA.Name = "colProductCode_GAA";
            // 
            // colProductName_GAA
            // 
            colProductName_GAA.HeaderText = "Название товара";
            colProductName_GAA.MinimumWidth = 6;
            colProductName_GAA.Name = "colProductName_GAA";
            // 
            // colStockQuantity_GAA
            // 
            colStockQuantity_GAA.HeaderText = "Кол-во на складе";
            colStockQuantity_GAA.MinimumWidth = 6;
            colStockQuantity_GAA.Name = "colStockQuantity_GAA";
            // 
            // colUnitPrice_GAA
            // 
            colUnitPrice_GAA.HeaderText = "Цена за ед.";
            colUnitPrice_GAA.MinimumWidth = 6;
            colUnitPrice_GAA.Name = "colUnitPrice_GAA";
            // 
            // colDescription_GAA
            // 
            colDescription_GAA.HeaderText = "Примечание";
            colDescription_GAA.MinimumWidth = 6;
            colDescription_GAA.Name = "colDescription_GAA";
            // 
            // colSupplierInfo_GAA
            // 
            colSupplierInfo_GAA.HeaderText = "Номер и ФИО поставщика";
            colSupplierInfo_GAA.MinimumWidth = 6;
            colSupplierInfo_GAA.Name = "colSupplierInfo_GAA";
            // 
            // colDeliveryDate_GAA
            // 
            colDeliveryDate_GAA.HeaderText = "Срок поставки";
            colDeliveryDate_GAA.MinimumWidth = 6;
            colDeliveryDate_GAA.Name = "colDeliveryDate_GAA";
            // 
            // colDeliveryAmount_GAA
            // 
            colDeliveryAmount_GAA.HeaderText = "Кол-во в поставке";
            colDeliveryAmount_GAA.MinimumWidth = 6;
            colDeliveryAmount_GAA.Name = "colDeliveryAmount_GAA";
            // 
            // groupBoxStatistics_GAA
            // 
            groupBoxStatistics_GAA.Controls.Add(textBoxOutputStats_GAA);
            groupBoxStatistics_GAA.Dock = DockStyle.Top;
            groupBoxStatistics_GAA.Location = new Point(0, 0);
            groupBoxStatistics_GAA.Name = "groupBoxStatistics_GAA";
            groupBoxStatistics_GAA.Size = new Size(378, 150);
            groupBoxStatistics_GAA.TabIndex = 0;
            groupBoxStatistics_GAA.TabStop = false;
            groupBoxStatistics_GAA.Text = "Статистика по складу";
            // 
            // textBoxOutputStats_GAA
            // 
            textBoxOutputStats_GAA.Dock = DockStyle.Fill;
            textBoxOutputStats_GAA.Location = new Point(3, 23);
            textBoxOutputStats_GAA.Multiline = true;
            textBoxOutputStats_GAA.Name = "textBoxOutputStats_GAA";
            textBoxOutputStats_GAA.ReadOnly = true;
            textBoxOutputStats_GAA.Size = new Size(372, 124);
            textBoxOutputStats_GAA.TabIndex = 0;
            // 
            // groupBoxChart_GAA
            // 
            groupBoxChart_GAA.Controls.Add(pictureBoxStockChart_GAA);
            groupBoxChart_GAA.Dock = DockStyle.Fill;
            groupBoxChart_GAA.Location = new Point(0, 150);
            groupBoxChart_GAA.Name = "groupBoxChart_GAA";
            groupBoxChart_GAA.Size = new Size(378, 398);
            groupBoxChart_GAA.TabIndex = 1;
            groupBoxChart_GAA.TabStop = false;
            groupBoxChart_GAA.Text = "Гистограмма остатков на складе";
            // 
            // pictureBoxStockChart_GAA
            // 
            pictureBoxStockChart_GAA.BackColor = Color.White;
            pictureBoxStockChart_GAA.Dock = DockStyle.Fill;
            pictureBoxStockChart_GAA.Location = new Point(3, 23);
            pictureBoxStockChart_GAA.Name = "pictureBoxStockChart_GAA";
            pictureBoxStockChart_GAA.Size = new Size(372, 372);
            pictureBoxStockChart_GAA.TabIndex = 0;
            pictureBoxStockChart_GAA.TabStop = false;
            // 
            // FormMain_GAA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 603);
            Controls.Add(splitContainerWorkspace_GAA);
            Controls.Add(toolStripActions_GAA);
            Controls.Add(menuStripMain_GAA);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStripMain_GAA;
            Name = "FormMain_GAA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Оптовая база | Гаитова А. А.";
            menuStripMain_GAA.ResumeLayout(false);
            menuStripMain_GAA.PerformLayout();
            toolStripActions_GAA.ResumeLayout(false);
            toolStripActions_GAA.PerformLayout();
            splitContainerWorkspace_GAA.Panel1.ResumeLayout(false);
            splitContainerWorkspace_GAA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerWorkspace_GAA).EndInit();
            splitContainerWorkspace_GAA.ResumeLayout(false);
            panelSearchFilter_GAA.ResumeLayout(false);
            panelSearchFilter_GAA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWholesale_GAA).EndInit();
            groupBoxStatistics_GAA.ResumeLayout(false);
            groupBoxStatistics_GAA.PerformLayout();
            groupBoxChart_GAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxStockChart_GAA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain_GAA;
        private ToolStripMenuItem toolStripMenuItemFile_GAA;
        private ToolStripMenuItem toolStripMenuItemHelp_GAA;
        private ToolStripMenuItem toolStripMenuItemOpen_GAA;
        private ToolStripMenuItem toolStripMenuItemSave_GAA;
        private ToolStripMenuItem toolStripMenuItemExit_GAA;
        private ToolStripMenuItem toolStripMenuItemGuide_GAA;
        private ToolStripMenuItem toolStripMenuItemAbout_GAA;
        private ToolStrip toolStripActions_GAA;
        private ToolStripButton toolStripButtonOpenFile_GAA;
        private ToolStripButton toolStripButtonSaveFile_GAA;
        private ToolStripButton toolStripButtonAddRow_GAA;
        private ToolStripButton toolStripButtonDeleteRow_GAA;
        private ToolStripButton toolStripButtonAbout_GAA;
        private ToolStripButton toolStripButtonGuide_GAA;
        private SplitContainer splitContainerWorkspace_GAA;
        private Panel panelSearchFilter_GAA;
        private Label labelSearchPrompt_GAA;
        private Button buttonExecuteSearch_GAA;
        private TextBox textBoxSearchQuery_GAA;
        private ComboBox comboBoxSortColumn_GAA;
        private Label labelSortPrompt_GAA;
        private Button buttonResetFilter_GAA;
        private Button buttonSortAsc_GAA;
        private Button buttonSortDesc_GAA;
        private DataGridView dataGridViewWholesale_GAA;
        private DataGridViewTextBoxColumn colProductCode_GAA;
        private DataGridViewTextBoxColumn colProductName_GAA;
        private DataGridViewTextBoxColumn colStockQuantity_GAA;
        private DataGridViewTextBoxColumn colUnitPrice_GAA;
        private DataGridViewTextBoxColumn colDescription_GAA;
        private DataGridViewTextBoxColumn colSupplierInfo_GAA;
        private DataGridViewTextBoxColumn colDeliveryDate_GAA;
        private DataGridViewTextBoxColumn colDeliveryAmount_GAA;
        private GroupBox groupBoxChart_GAA;
        private PictureBox pictureBoxStockChart_GAA;
        private GroupBox groupBoxStatistics_GAA;
        private TextBox textBoxOutputStats_GAA;
        private ToolTip toolTipHelper_GAA;
    }
}
