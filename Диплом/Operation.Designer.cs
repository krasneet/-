namespace Диплом
{
    partial class Operation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Operation));
            this.лавка_игрDataSet = new Диплом.Лавка_игрDataSet();
            this.операцияBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.операцияTableAdapter = new Диплом.Лавка_игрDataSetTableAdapters.ОперацияTableAdapter();
            this.tableAdapterManager = new Диплом.Лавка_игрDataSetTableAdapters.TableAdapterManager();
            this.операцияBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.операцияBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.операцияDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonDelOp = new System.Windows.Forms.Button();
            this.buttonEditOp = new System.Windows.Forms.Button();
            this.buttonAddOp = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonExportExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.лавка_игрDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.операцияBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.операцияBindingNavigator)).BeginInit();
            this.операцияBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.операцияDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // лавка_игрDataSet
            // 
            this.лавка_игрDataSet.DataSetName = "Лавка_игрDataSet";
            this.лавка_игрDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // операцияBindingSource
            // 
            this.операцияBindingSource.DataMember = "Операция";
            this.операцияBindingSource.DataSource = this.лавка_игрDataSet;
            // 
            // операцияTableAdapter
            // 
            this.операцияTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = Диплом.Лавка_игрDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.КатегорияTableAdapter = null;
            this.tableAdapterManager.ОперацияTableAdapter = this.операцияTableAdapter;
            this.tableAdapterManager.ПользовательTableAdapter = null;
            this.tableAdapterManager.ПоставщикTableAdapter = null;
            this.tableAdapterManager.РольTableAdapter = null;
            this.tableAdapterManager.ТипОперацииTableAdapter = null;
            this.tableAdapterManager.ТоварTableAdapter = null;
            // 
            // операцияBindingNavigator
            // 
            this.операцияBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.операцияBindingNavigator.BindingSource = this.операцияBindingSource;
            this.операцияBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.операцияBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.операцияBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.операцияBindingNavigatorSaveItem});
            this.операцияBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.операцияBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.операцияBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.операцияBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.операцияBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.операцияBindingNavigator.Name = "операцияBindingNavigator";
            this.операцияBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.операцияBindingNavigator.Size = new System.Drawing.Size(893, 25);
            this.операцияBindingNavigator.TabIndex = 0;
            this.операцияBindingNavigator.Text = "bindingNavigator1";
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
            // операцияBindingNavigatorSaveItem
            // 
            this.операцияBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.операцияBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("операцияBindingNavigatorSaveItem.Image")));
            this.операцияBindingNavigatorSaveItem.Name = "операцияBindingNavigatorSaveItem";
            this.операцияBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.операцияBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.операцияBindingNavigatorSaveItem.Click += new System.EventHandler(this.операцияBindingNavigatorSaveItem_Click);
            // 
            // операцияDataGridView
            // 
            this.операцияDataGridView.AutoGenerateColumns = false;
            this.операцияDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.операцияDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8});
            this.операцияDataGridView.DataSource = this.операцияBindingSource;
            this.операцияDataGridView.Location = new System.Drawing.Point(12, 28);
            this.операцияDataGridView.Name = "операцияDataGridView";
            this.операцияDataGridView.Size = new System.Drawing.Size(859, 220);
            this.операцияDataGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "id_операции";
            this.dataGridViewTextBoxColumn1.HeaderText = "id_операции";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "id_типа_операции";
            this.dataGridViewTextBoxColumn2.HeaderText = "id_типа_операции";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "id_товара";
            this.dataGridViewTextBoxColumn3.HeaderText = "id_товара";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "количество";
            this.dataGridViewTextBoxColumn4.HeaderText = "количество";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "дата_операции";
            this.dataGridViewTextBoxColumn5.HeaderText = "дата_операции";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "номер_документа";
            this.dataGridViewTextBoxColumn6.HeaderText = "номер_документа";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "id_пользователя";
            this.dataGridViewTextBoxColumn7.HeaderText = "id_пользователя";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "примечание";
            this.dataGridViewTextBoxColumn8.HeaderText = "примечание";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // buttonDelOp
            // 
            this.buttonDelOp.Location = new System.Drawing.Point(403, 364);
            this.buttonDelOp.Name = "buttonDelOp";
            this.buttonDelOp.Size = new System.Drawing.Size(82, 41);
            this.buttonDelOp.TabIndex = 9;
            this.buttonDelOp.Text = "Удалить";
            this.buttonDelOp.UseVisualStyleBackColor = true;
            this.buttonDelOp.Click += new System.EventHandler(this.buttonDelOp_Click);
            // 
            // buttonEditOp
            // 
            this.buttonEditOp.Location = new System.Drawing.Point(291, 364);
            this.buttonEditOp.Name = "buttonEditOp";
            this.buttonEditOp.Size = new System.Drawing.Size(106, 41);
            this.buttonEditOp.TabIndex = 8;
            this.buttonEditOp.Text = "Редактировать";
            this.buttonEditOp.UseVisualStyleBackColor = true;
            this.buttonEditOp.Click += new System.EventHandler(this.buttonEditOp_Click);
            // 
            // buttonAddOp
            // 
            this.buttonAddOp.Location = new System.Drawing.Point(206, 364);
            this.buttonAddOp.Name = "buttonAddOp";
            this.buttonAddOp.Size = new System.Drawing.Size(79, 41);
            this.buttonAddOp.TabIndex = 7;
            this.buttonAddOp.Text = "Добавить";
            this.buttonAddOp.UseVisualStyleBackColor = true;
            this.buttonAddOp.Click += new System.EventHandler(this.buttonAddOp_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(491, 364);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 41);
            this.buttonSave.TabIndex = 10;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonExportExcel
            // 
            this.buttonExportExcel.Location = new System.Drawing.Point(572, 364);
            this.buttonExportExcel.Name = "buttonExportExcel";
            this.buttonExportExcel.Size = new System.Drawing.Size(75, 41);
            this.buttonExportExcel.TabIndex = 16;
            this.buttonExportExcel.Text = "Экспорт";
            this.buttonExportExcel.UseVisualStyleBackColor = true;
            this.buttonExportExcel.Click += new System.EventHandler(this.buttonExportExcel_Click);
            // 
            // Operation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(893, 450);
            this.Controls.Add(this.buttonExportExcel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonDelOp);
            this.Controls.Add(this.buttonEditOp);
            this.Controls.Add(this.buttonAddOp);
            this.Controls.Add(this.операцияDataGridView);
            this.Controls.Add(this.операцияBindingNavigator);
            this.Name = "Operation";
            this.Text = "Operation";
            this.Load += new System.EventHandler(this.Operation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.лавка_игрDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.операцияBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.операцияBindingNavigator)).EndInit();
            this.операцияBindingNavigator.ResumeLayout(false);
            this.операцияBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.операцияDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Лавка_игрDataSet лавка_игрDataSet;
        private System.Windows.Forms.BindingSource операцияBindingSource;
        private Лавка_игрDataSetTableAdapters.ОперацияTableAdapter операцияTableAdapter;
        private Лавка_игрDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator операцияBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton операцияBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView операцияDataGridView;
        private System.Windows.Forms.Button buttonDelOp;
        private System.Windows.Forms.Button buttonEditOp;
        private System.Windows.Forms.Button buttonAddOp;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.Button buttonExportExcel;
    }
}