namespace Диплом
{
    partial class User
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idтовараDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.артикулDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.наименованиеDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idкатегорииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idпоставщикаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ценазакупкиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ценапродажиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.количествоDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.описаниеDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.датасозданияDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.датаобновленияDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.товарBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.лавка_игрDataSet = new Диплом.Лавка_игрDataSet();
            this.товарTableAdapter = new Диплом.Лавка_игрDataSetTableAdapters.ТоварTableAdapter();
            this.buttonAddUser = new System.Windows.Forms.Button();
            this.buttonEditUser = new System.Windows.Forms.Button();
            this.buttonDelUser = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonExportExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.товарBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.лавка_игрDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idтовараDataGridViewTextBoxColumn,
            this.артикулDataGridViewTextBoxColumn,
            this.наименованиеDataGridViewTextBoxColumn,
            this.idкатегорииDataGridViewTextBoxColumn,
            this.idпоставщикаDataGridViewTextBoxColumn,
            this.ценазакупкиDataGridViewTextBoxColumn,
            this.ценапродажиDataGridViewTextBoxColumn,
            this.количествоDataGridViewTextBoxColumn,
            this.описаниеDataGridViewTextBoxColumn,
            this.датасозданияDataGridViewTextBoxColumn,
            this.датаобновленияDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.товарBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(4, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1145, 334);
            this.dataGridView1.TabIndex = 0;
            // 
            // idтовараDataGridViewTextBoxColumn
            // 
            this.idтовараDataGridViewTextBoxColumn.DataPropertyName = "id_товара";
            this.idтовараDataGridViewTextBoxColumn.HeaderText = "id_товара";
            this.idтовараDataGridViewTextBoxColumn.Name = "idтовараDataGridViewTextBoxColumn";
            this.idтовараDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // артикулDataGridViewTextBoxColumn
            // 
            this.артикулDataGridViewTextBoxColumn.DataPropertyName = "артикул";
            this.артикулDataGridViewTextBoxColumn.HeaderText = "артикул";
            this.артикулDataGridViewTextBoxColumn.Name = "артикулDataGridViewTextBoxColumn";
            // 
            // наименованиеDataGridViewTextBoxColumn
            // 
            this.наименованиеDataGridViewTextBoxColumn.DataPropertyName = "наименование";
            this.наименованиеDataGridViewTextBoxColumn.HeaderText = "наименование";
            this.наименованиеDataGridViewTextBoxColumn.Name = "наименованиеDataGridViewTextBoxColumn";
            // 
            // idкатегорииDataGridViewTextBoxColumn
            // 
            this.idкатегорииDataGridViewTextBoxColumn.DataPropertyName = "id_категории";
            this.idкатегорииDataGridViewTextBoxColumn.HeaderText = "id_категории";
            this.idкатегорииDataGridViewTextBoxColumn.Name = "idкатегорииDataGridViewTextBoxColumn";
            // 
            // idпоставщикаDataGridViewTextBoxColumn
            // 
            this.idпоставщикаDataGridViewTextBoxColumn.DataPropertyName = "id_поставщика";
            this.idпоставщикаDataGridViewTextBoxColumn.HeaderText = "id_поставщика";
            this.idпоставщикаDataGridViewTextBoxColumn.Name = "idпоставщикаDataGridViewTextBoxColumn";
            // 
            // ценазакупкиDataGridViewTextBoxColumn
            // 
            this.ценазакупкиDataGridViewTextBoxColumn.DataPropertyName = "цена_закупки";
            this.ценазакупкиDataGridViewTextBoxColumn.HeaderText = "цена_закупки";
            this.ценазакупкиDataGridViewTextBoxColumn.Name = "ценазакупкиDataGridViewTextBoxColumn";
            // 
            // ценапродажиDataGridViewTextBoxColumn
            // 
            this.ценапродажиDataGridViewTextBoxColumn.DataPropertyName = "цена_продажи";
            this.ценапродажиDataGridViewTextBoxColumn.HeaderText = "цена_продажи";
            this.ценапродажиDataGridViewTextBoxColumn.Name = "ценапродажиDataGridViewTextBoxColumn";
            // 
            // количествоDataGridViewTextBoxColumn
            // 
            this.количествоDataGridViewTextBoxColumn.DataPropertyName = "количество";
            this.количествоDataGridViewTextBoxColumn.HeaderText = "количество";
            this.количествоDataGridViewTextBoxColumn.Name = "количествоDataGridViewTextBoxColumn";
            // 
            // описаниеDataGridViewTextBoxColumn
            // 
            this.описаниеDataGridViewTextBoxColumn.DataPropertyName = "описание";
            this.описаниеDataGridViewTextBoxColumn.HeaderText = "описание";
            this.описаниеDataGridViewTextBoxColumn.Name = "описаниеDataGridViewTextBoxColumn";
            // 
            // датасозданияDataGridViewTextBoxColumn
            // 
            this.датасозданияDataGridViewTextBoxColumn.DataPropertyName = "дата_создания";
            this.датасозданияDataGridViewTextBoxColumn.HeaderText = "дата_создания";
            this.датасозданияDataGridViewTextBoxColumn.Name = "датасозданияDataGridViewTextBoxColumn";
            // 
            // датаобновленияDataGridViewTextBoxColumn
            // 
            this.датаобновленияDataGridViewTextBoxColumn.DataPropertyName = "дата_обновления";
            this.датаобновленияDataGridViewTextBoxColumn.HeaderText = "дата_обновления";
            this.датаобновленияDataGridViewTextBoxColumn.Name = "датаобновленияDataGridViewTextBoxColumn";
            // 
            // товарBindingSource
            // 
            this.товарBindingSource.DataMember = "Товар";
            this.товарBindingSource.DataSource = this.лавка_игрDataSet;
            // 
            // лавка_игрDataSet
            // 
            this.лавка_игрDataSet.DataSetName = "Лавка_игрDataSet";
            this.лавка_игрDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // товарTableAdapter
            // 
            this.товарTableAdapter.ClearBeforeFill = true;
            // 
            // buttonAddUser
            // 
            this.buttonAddUser.Location = new System.Drawing.Point(400, 352);
            this.buttonAddUser.Name = "buttonAddUser";
            this.buttonAddUser.Size = new System.Drawing.Size(79, 41);
            this.buttonAddUser.TabIndex = 1;
            this.buttonAddUser.Text = "Добавить";
            this.buttonAddUser.UseVisualStyleBackColor = true;
            this.buttonAddUser.Click += new System.EventHandler(this.buttonAddUser_Click);
            // 
            // buttonEditUser
            // 
            this.buttonEditUser.Location = new System.Drawing.Point(485, 352);
            this.buttonEditUser.Name = "buttonEditUser";
            this.buttonEditUser.Size = new System.Drawing.Size(106, 41);
            this.buttonEditUser.TabIndex = 2;
            this.buttonEditUser.Text = "Редактировать";
            this.buttonEditUser.UseVisualStyleBackColor = true;
            this.buttonEditUser.Click += new System.EventHandler(this.buttonEditUser_Click);
            // 
            // buttonDelUser
            // 
            this.buttonDelUser.Location = new System.Drawing.Point(597, 352);
            this.buttonDelUser.Name = "buttonDelUser";
            this.buttonDelUser.Size = new System.Drawing.Size(82, 41);
            this.buttonDelUser.TabIndex = 3;
            this.buttonDelUser.Text = "Удалить";
            this.buttonDelUser.UseVisualStyleBackColor = true;
            this.buttonDelUser.Click += new System.EventHandler(this.buttonDelUser_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(685, 352);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 41);
            this.buttonSave.TabIndex = 4;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonExportExcel
            // 
            this.buttonExportExcel.Location = new System.Drawing.Point(766, 352);
            this.buttonExportExcel.Name = "buttonExportExcel";
            this.buttonExportExcel.Size = new System.Drawing.Size(75, 41);
            this.buttonExportExcel.TabIndex = 16;
            this.buttonExportExcel.Text = "Экспорт";
            this.buttonExportExcel.UseVisualStyleBackColor = true;
            this.buttonExportExcel.Click += new System.EventHandler(this.buttonExportExcel_Click);
            // 
            // User
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1161, 450);
            this.Controls.Add(this.buttonExportExcel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonDelUser);
            this.Controls.Add(this.buttonEditUser);
            this.Controls.Add(this.buttonAddUser);
            this.Controls.Add(this.dataGridView1);
            this.Name = "User";
            this.Text = "User";
            this.Load += new System.EventHandler(this.Admin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.товарBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.лавка_игрDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Лавка_игрDataSet лавка_игрDataSet;
        private System.Windows.Forms.BindingSource товарBindingSource;
        private Лавка_игрDataSetTableAdapters.ТоварTableAdapter товарTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idтовараDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn артикулDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn наименованиеDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idкатегорииDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idпоставщикаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ценазакупкиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ценапродажиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn количествоDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn описаниеDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn датасозданияDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn датаобновленияDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button buttonAddUser;
        private System.Windows.Forms.Button buttonEditUser;
        private System.Windows.Forms.Button buttonDelUser;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonExportExcel;
    }
}