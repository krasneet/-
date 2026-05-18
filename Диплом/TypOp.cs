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
    public partial class TypOp : Form
    {
        public TypOp()
        {
            InitializeComponent();
        }

        private void TypOp_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "лавка_игрDataSet.ТипОперации". При необходимости она может быть перемещена или удалена.
            this.типОперацииTableAdapter.Fill(this.лавка_игрDataSet.ТипОперации);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dataGridView1.Columns["id_типа_операции"] != null)
                dataGridView1.Columns["id_типа_операции"].Visible = false;
        }

        private void buttonAddPostav_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow newRow = лавка_игрDataSet.ТипОперации.NewRow();

                newRow["наименование_типа"] = "Новый тип";

                лавка_игрDataSet.ТипОперации.Rows.Add(newRow);

                dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[1];
                dataGridView1.BeginEdit(true);

                MessageBox.Show("Введите название типа операции и сохраните изменения через кнопку Сохранить",
                    "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEditPostav_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView1.CurrentCell = dataGridView1.CurrentRow.Cells[1];
            dataGridView1.BeginEdit(true);

            MessageBox.Show("Измените название и сохраните изменения через кнопку Сохранить",
                "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonDelPostav_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (лавка_игрDataSet.ТипОперации.Rows.Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int typeId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            DataRow[] linkedOperations = лавка_игрDataSet.Операция.Select($"id_типа_операции = {typeId}");
            if (linkedOperations.Length > 0)
            {
                MessageBox.Show($"Нельзя удалить этот тип операции! К нему привязано {linkedOperations.Length} операций.\n" +
                    "Сначала удалите или переназначьте операции этого типа.",
                    "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow[] rowsToDelete = лавка_игрDataSet.ТипОперации.Select($"id_типа_операции = {typeId}");

            if (rowsToDelete.Length == 0)
            {
                MessageBox.Show("Запись не найдена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow rowToDelete = rowsToDelete[0];
            string typeName = rowToDelete["наименование_типа"].ToString();

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить тип операции: {typeName} (ID = {typeId})?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    rowToDelete.Delete();

                    this.типОперацииTableAdapter.Update(this.лавка_игрDataSet.ТипОперации);

                    this.типОперацииTableAdapter.Fill(this.лавка_игрDataSet.ТипОперации);

                    dataGridView1.ClearSelection();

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
                dataGridView1.EndEdit();

                foreach (DataRow row in лавка_игрDataSet.ТипОперации.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        if (string.IsNullOrEmpty(row["наименование_типа"].ToString()))
                        {
                            MessageBox.Show("Заполните поле Наименование типа операции", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                int rowsAffected = this.типОперацииTableAdapter.Update(this.лавка_игрDataSet.ТипОперации);

                this.типОперацииTableAdapter.Fill(this.лавка_игрDataSet.ТипОперации);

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
            ExcelExporter.ExportToExcelWithDialog(dataGridView1, "Список_типов_операций");
        }
    }
}
