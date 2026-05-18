namespace Диплом
{
    partial class TypOp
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
            this.idтипаоперацииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.наименованиетипаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.типОперацииBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.лавка_игрDataSet = new Диплом.Лавка_игрDataSet();
            this.типОперацииTableAdapter = new Диплом.Лавка_игрDataSetTableAdapters.ТипОперацииTableAdapter();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonDelPostav = new System.Windows.Forms.Button();
            this.buttonEditPostav = new System.Windows.Forms.Button();
            this.buttonAddPostav = new System.Windows.Forms.Button();
            this.buttonExportExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.типОперацииBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.лавка_игрDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idтипаоперацииDataGridViewTextBoxColumn,
            this.наименованиетипаDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.типОперацииBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(265, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(245, 379);
            this.dataGridView1.TabIndex = 0;
            // 
            // idтипаоперацииDataGridViewTextBoxColumn
            // 
            this.idтипаоперацииDataGridViewTextBoxColumn.DataPropertyName = "id_типа_операции";
            this.idтипаоперацииDataGridViewTextBoxColumn.HeaderText = "id_типа_операции";
            this.idтипаоперацииDataGridViewTextBoxColumn.Name = "idтипаоперацииDataGridViewTextBoxColumn";
            this.idтипаоперацииDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // наименованиетипаDataGridViewTextBoxColumn
            // 
            this.наименованиетипаDataGridViewTextBoxColumn.DataPropertyName = "наименование_типа";
            this.наименованиетипаDataGridViewTextBoxColumn.HeaderText = "наименование_типа";
            this.наименованиетипаDataGridViewTextBoxColumn.Name = "наименованиетипаDataGridViewTextBoxColumn";
            // 
            // типОперацииBindingSource
            // 
            this.типОперацииBindingSource.DataMember = "ТипОперации";
            this.типОперацииBindingSource.DataSource = this.лавка_игрDataSet;
            // 
            // лавка_игрDataSet
            // 
            this.лавка_игрDataSet.DataSetName = "Лавка_игрDataSet";
            this.лавка_игрDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // типОперацииTableAdapter
            // 
            this.типОперацииTableAdapter.ClearBeforeFill = true;
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(449, 397);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 41);
            this.buttonSave.TabIndex = 11;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonDelPostav
            // 
            this.buttonDelPostav.Location = new System.Drawing.Point(361, 397);
            this.buttonDelPostav.Name = "buttonDelPostav";
            this.buttonDelPostav.Size = new System.Drawing.Size(82, 41);
            this.buttonDelPostav.TabIndex = 10;
            this.buttonDelPostav.Text = "Удалить";
            this.buttonDelPostav.UseVisualStyleBackColor = true;
            this.buttonDelPostav.Click += new System.EventHandler(this.buttonDelPostav_Click);
            // 
            // buttonEditPostav
            // 
            this.buttonEditPostav.Location = new System.Drawing.Point(249, 397);
            this.buttonEditPostav.Name = "buttonEditPostav";
            this.buttonEditPostav.Size = new System.Drawing.Size(106, 41);
            this.buttonEditPostav.TabIndex = 9;
            this.buttonEditPostav.Text = "Редактировать";
            this.buttonEditPostav.UseVisualStyleBackColor = true;
            this.buttonEditPostav.Click += new System.EventHandler(this.buttonEditPostav_Click);
            // 
            // buttonAddPostav
            // 
            this.buttonAddPostav.Location = new System.Drawing.Point(164, 397);
            this.buttonAddPostav.Name = "buttonAddPostav";
            this.buttonAddPostav.Size = new System.Drawing.Size(79, 41);
            this.buttonAddPostav.TabIndex = 8;
            this.buttonAddPostav.Text = "Добавить";
            this.buttonAddPostav.UseVisualStyleBackColor = true;
            this.buttonAddPostav.Click += new System.EventHandler(this.buttonAddPostav_Click);
            // 
            // buttonExportExcel
            // 
            this.buttonExportExcel.Location = new System.Drawing.Point(530, 397);
            this.buttonExportExcel.Name = "buttonExportExcel";
            this.buttonExportExcel.Size = new System.Drawing.Size(75, 41);
            this.buttonExportExcel.TabIndex = 16;
            this.buttonExportExcel.Text = "Экспорт";
            this.buttonExportExcel.UseVisualStyleBackColor = true;
            this.buttonExportExcel.Click += new System.EventHandler(this.buttonExportExcel_Click);
            // 
            // TypOp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonExportExcel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonDelPostav);
            this.Controls.Add(this.buttonEditPostav);
            this.Controls.Add(this.buttonAddPostav);
            this.Controls.Add(this.dataGridView1);
            this.Name = "TypOp";
            this.Text = "TypOp";
            this.Load += new System.EventHandler(this.TypOp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.типОперацииBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.лавка_игрDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Лавка_игрDataSet лавка_игрDataSet;
        private System.Windows.Forms.BindingSource типОперацииBindingSource;
        private Лавка_игрDataSetTableAdapters.ТипОперацииTableAdapter типОперацииTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idтипаоперацииDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn наименованиетипаDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonDelPostav;
        private System.Windows.Forms.Button buttonEditPostav;
        private System.Windows.Forms.Button buttonAddPostav;
        private System.Windows.Forms.Button buttonExportExcel;
    }
}