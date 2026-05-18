namespace Диплом
{
    partial class Category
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Category));
            this.buttonDelCa = new System.Windows.Forms.Button();
            this.buttonEditCa = new System.Windows.Forms.Button();
            this.buttonAddCa = new System.Windows.Forms.Button();
            this.лавка_игрDataSet = new Диплом.Лавка_игрDataSet();
            this.категорияBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.категорияTableAdapter = new Диплом.Лавка_игрDataSetTableAdapters.КатегорияTableAdapter();
            this.tableAdapterManager = new Диплом.Лавка_игрDataSetTableAdapters.TableAdapterManager();
            this.категорияBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.категорияBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.категорияDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonExportExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.лавка_игрDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.категорияBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.категорияBindingNavigator)).BeginInit();
            this.категорияBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.категорияDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonDelCa
            // 
            this.buttonDelCa.Location = new System.Drawing.Point(364, 353);
            this.buttonDelCa.Name = "buttonDelCa";
            this.buttonDelCa.Size = new System.Drawing.Size(82, 41);
            this.buttonDelCa.TabIndex = 6;
            this.buttonDelCa.Text = "Удалить";
            this.buttonDelCa.UseVisualStyleBackColor = true;
            this.buttonDelCa.Click += new System.EventHandler(this.buttonDelCa_Click);
            // 
            // buttonEditCa
            // 
            this.buttonEditCa.Location = new System.Drawing.Point(252, 353);
            this.buttonEditCa.Name = "buttonEditCa";
            this.buttonEditCa.Size = new System.Drawing.Size(106, 41);
            this.buttonEditCa.TabIndex = 5;
            this.buttonEditCa.Text = "Редактировать";
            this.buttonEditCa.UseVisualStyleBackColor = true;
            this.buttonEditCa.Click += new System.EventHandler(this.buttonEditCa_Click);
            // 
            // buttonAddCa
            // 
            this.buttonAddCa.Location = new System.Drawing.Point(167, 353);
            this.buttonAddCa.Name = "buttonAddCa";
            this.buttonAddCa.Size = new System.Drawing.Size(79, 41);
            this.buttonAddCa.TabIndex = 4;
            this.buttonAddCa.Text = "Добавить";
            this.buttonAddCa.UseVisualStyleBackColor = true;
            this.buttonAddCa.Click += new System.EventHandler(this.buttonAddCa_Click);
            // 
            // лавка_игрDataSet
            // 
            this.лавка_игрDataSet.DataSetName = "Лавка_игрDataSet";
            this.лавка_игрDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // категорияBindingSource
            // 
            this.категорияBindingSource.DataMember = "Категория";
            this.категорияBindingSource.DataSource = this.лавка_игрDataSet;
            // 
            // категорияTableAdapter
            // 
            this.категорияTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = Диплом.Лавка_игрDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.КатегорияTableAdapter = this.категорияTableAdapter;
            this.tableAdapterManager.ОперацияTableAdapter = null;
            this.tableAdapterManager.ПользовательTableAdapter = null;
            this.tableAdapterManager.ПоставщикTableAdapter = null;
            this.tableAdapterManager.РольTableAdapter = null;
            this.tableAdapterManager.ТипОперацииTableAdapter = null;
            this.tableAdapterManager.ТоварTableAdapter = null;
            // 
            // категорияBindingNavigator
            // 
            this.категорияBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.категорияBindingNavigator.BindingSource = this.категорияBindingSource;
            this.категорияBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.категорияBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.категорияBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.категорияBindingNavigatorSaveItem});
            this.категорияBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.категорияBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.категорияBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.категорияBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.категорияBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.категорияBindingNavigator.Name = "категорияBindingNavigator";
            this.категорияBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.категорияBindingNavigator.Size = new System.Drawing.Size(800, 25);
            this.категорияBindingNavigator.TabIndex = 7;
            this.категорияBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // категорияBindingNavigatorSaveItem
            // 
            this.категорияBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.категорияBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("категорияBindingNavigatorSaveItem.Image")));
            this.категорияBindingNavigatorSaveItem.Name = "категорияBindingNavigatorSaveItem";
            this.категорияBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.категорияBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.категорияBindingNavigatorSaveItem.Click += new System.EventHandler(this.категорияBindingNavigatorSaveItem_Click);
            // 
            // категорияDataGridView
            // 
            this.категорияDataGridView.AutoGenerateColumns = false;
            this.категорияDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.категорияDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.категорияDataGridView.DataSource = this.категорияBindingSource;
            this.категорияDataGridView.Location = new System.Drawing.Point(239, 75);
            this.категорияDataGridView.Name = "категорияDataGridView";
            this.категорияDataGridView.Size = new System.Drawing.Size(279, 226);
            this.категорияDataGridView.TabIndex = 7;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "id_категории";
            this.dataGridViewTextBoxColumn1.HeaderText = "id_категории";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "наименование_категории";
            this.dataGridViewTextBoxColumn2.HeaderText = "наименование_категории";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(452, 353);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 41);
            this.buttonSave.TabIndex = 8;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonExportExcel
            // 
            this.buttonExportExcel.Location = new System.Drawing.Point(533, 353);
            this.buttonExportExcel.Name = "buttonExportExcel";
            this.buttonExportExcel.Size = new System.Drawing.Size(75, 41);
            this.buttonExportExcel.TabIndex = 16;
            this.buttonExportExcel.Text = "Экспорт";
            this.buttonExportExcel.UseVisualStyleBackColor = true;
            this.buttonExportExcel.Click += new System.EventHandler(this.buttonExportExcel_Click);
            // 
            // Category
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonExportExcel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.категорияDataGridView);
            this.Controls.Add(this.категорияBindingNavigator);
            this.Controls.Add(this.buttonDelCa);
            this.Controls.Add(this.buttonEditCa);
            this.Controls.Add(this.buttonAddCa);
            this.Name = "Category";
            this.Text = "Category";
            this.Load += new System.EventHandler(this.Category_Load);
            ((System.ComponentModel.ISupportInitialize)(this.лавка_игрDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.категорияBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.категорияBindingNavigator)).EndInit();
            this.категорияBindingNavigator.ResumeLayout(false);
            this.категорияBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.категорияDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonDelCa;
        private System.Windows.Forms.Button buttonEditCa;
        private System.Windows.Forms.Button buttonAddCa;
        private Лавка_игрDataSet лавка_игрDataSet;
        private System.Windows.Forms.BindingSource категорияBindingSource;
        private Лавка_игрDataSetTableAdapters.КатегорияTableAdapter категорияTableAdapter;
        private Лавка_игрDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator категорияBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton категорияBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView категорияDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonExportExcel;
    }
}