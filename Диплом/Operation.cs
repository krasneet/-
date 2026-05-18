using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Диплом
{
    public partial class Operation : Form
    {
        public Operation()
        {
            InitializeComponent();
        }

        private void операцияBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.операцияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.лавка_игрDataSet);

        }

        private void Operation_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "лавка_игрDataSet.Операция". При необходимости она может быть перемещена или удалена.
            this.операцияTableAdapter.Fill(this.лавка_игрDataSet.Операция);

            операцияDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            if (операцияDataGridView.Columns["id_операции"] != null)
                операцияDataGridView.Columns["id_операции"].Visible = false;
        }

        private void buttonAddOp_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow newRow = лавка_игрDataSet.Операция.NewRow();

                newRow["id_типа_операции"] = 1;        
                newRow["id_товара"] = 1;               
                newRow["количество"] = 1;
                newRow["дата_операции"] = DateTime.Now;
                newRow["номер_документа"] = "Новый";
                newRow["id_пользователя"] = 1; 
                newRow["примечание"] = "";

                лавка_игрDataSet.Операция.Rows.Add(newRow);

                операцияDataGridView.CurrentCell = операцияDataGridView.Rows[операцияDataGridView.Rows.Count - 1].Cells[1];
                операцияDataGridView.BeginEdit(true);

                MessageBox.Show("Введите данные и сохраните изменения через кнопку Сохранить",
                    "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEditOp_Click(object sender, EventArgs e)
        {
            if (операцияDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            операцияDataGridView.CurrentCell = операцияDataGridView.CurrentRow.Cells[1];
            операцияDataGridView.BeginEdit(true);

            MessageBox.Show("Измените данные и сохраните изменения через кнопку Сохранить",
                "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonDelOp_Click(object sender, EventArgs e)
        {
            if (операцияDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (лавка_игрDataSet.Операция.Rows.Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int operationId = Convert.ToInt32(операцияDataGridView.CurrentRow.Cells[0].Value);

            DataRow[] rowsToDelete = лавка_игрDataSet.Операция.Select($"id_операции = {operationId}");

            if (rowsToDelete.Length == 0)
            {
                MessageBox.Show("Запись не найдена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow rowToDelete = rowsToDelete[0];
            string operationInfo = $"ID операции: {operationId}";

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить операцию: {operationInfo}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    rowToDelete.Delete();

                    this.операцияTableAdapter.Update(this.лавка_игрDataSet.Операция);

                    this.операцияTableAdapter.Fill(this.лавка_игрDataSet.Операция);

                    операцияDataGridView.ClearSelection();

                    MessageBox.Show("Запись успешно удалена", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                операцияDataGridView.EndEdit();

                foreach (DataRow row in лавка_игрDataSet.Операция.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        if (row["id_типа_операции"] == DBNull.Value || Convert.ToInt32(row["id_типа_операции"]) == 0)
                        {
                            MessageBox.Show("Выберите тип операции", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (row["id_товара"] == DBNull.Value || Convert.ToInt32(row["id_товара"]) == 0)
                        {
                            MessageBox.Show("Выберите товар", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (row["количество"] == DBNull.Value || Convert.ToInt32(row["количество"]) <= 0)
                        {
                            MessageBox.Show("Количество должно быть больше 0", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (row["id_пользователя"] == DBNull.Value || Convert.ToInt32(row["id_пользователя"]) == 0)
                        {
                            MessageBox.Show("Выберите пользователя", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                int rowsAffected = this.операцияTableAdapter.Update(this.лавка_игрDataSet.Операция);

                this.операцияTableAdapter.Fill(this.лавка_игрDataSet.Операция);

                MessageBox.Show($"Изменения успешно сохранены. Обработано записей: {rowsAffected}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExportExcel_Click(object sender, EventArgs e)
        {
            ExcelExporter.ExportToExcelWithDialog(операцияDataGridView, "Список_операций");
        }
    }
}
