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
    public partial class Postav : Form
    {
        public Postav()
        {
            InitializeComponent();
        }

        private void поставщикBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.поставщикBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.лавка_игрDataSet);

        }

        private void Postav_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "лавка_игрDataSet.Поставщик". При необходимости она может быть перемещена или удалена.
            this.поставщикTableAdapter.Fill(this.лавка_игрDataSet.Поставщик);

            поставщикDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (поставщикDataGridView.Columns["id_поставщика"] != null)
                поставщикDataGridView.Columns["id_поставщика"].Visible = false;
        }

        private void buttonAddPostav_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow newRow = лавка_игрDataSet.Поставщик.NewRow();

                newRow["наименование"] = "Новый поставщик";
                newRow["контактное_лицо"] = "";
                newRow["телефон"] = "";
                newRow["электронная_почта"] = "";
                newRow["адрес"] = "";

                лавка_игрDataSet.Поставщик.Rows.Add(newRow);

                поставщикDataGridView.CurrentCell = поставщикDataGridView.Rows[поставщикDataGridView.Rows.Count - 1].Cells[1];
                поставщикDataGridView.BeginEdit(true);

                MessageBox.Show("Введите данные и сохраните изменения через кнопку Сохранить",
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
            if (поставщикDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            поставщикDataGridView.CurrentCell = поставщикDataGridView.CurrentRow.Cells[1];
            поставщикDataGridView.BeginEdit(true);

            MessageBox.Show("Измените данные и сохраните изменения через кнопку Сохранить",
                "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonDelPostav_Click(object sender, EventArgs e)
        {
            if (поставщикDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (лавка_игрDataSet.Поставщик.Rows.Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int supplierId = Convert.ToInt32(поставщикDataGridView.CurrentRow.Cells[0].Value);

            DataRow[] linkedProducts = лавка_игрDataSet.Товар.Select($"id_поставщика = {supplierId}");
            if (linkedProducts.Length > 0)
            {
                MessageBox.Show($"Нельзя удалить этого поставщика! К нему привязано {linkedProducts.Length} товаров.\n" +
                    "Сначала удалите или переназначьте товары этого поставщика.",
                    "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow[] rowsToDelete = лавка_игрDataSet.Поставщик.Select($"id_поставщика = {supplierId}");

            if (rowsToDelete.Length == 0)
            {
                MessageBox.Show("Запись не найдена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow rowToDelete = rowsToDelete[0];
            string supplierName = rowToDelete["наименование"].ToString();

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить поставщика: {supplierName} (ID = {supplierId})?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    rowToDelete.Delete();

                    this.поставщикTableAdapter.Update(this.лавка_игрDataSet.Поставщик);

                    this.поставщикTableAdapter.Fill(this.лавка_игрDataSet.Поставщик);

                    поставщикDataGridView.ClearSelection();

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
                поставщикDataGridView.EndEdit();

                foreach (DataRow row in лавка_игрDataSet.Поставщик.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        if (string.IsNullOrEmpty(row["наименование"].ToString()))
                        {
                            MessageBox.Show("Заполните поле Наименование поставщика", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                int rowsAffected = this.поставщикTableAdapter.Update(this.лавка_игрDataSet.Поставщик);

                this.поставщикTableAdapter.Fill(this.лавка_игрDataSet.Поставщик);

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
            ExcelExporter.ExportToExcelWithDialog(поставщикDataGridView, "Список_поставщиков");
        }
    }
}
