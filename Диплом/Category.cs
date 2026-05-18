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
    public partial class Category : Form
    {
        public Category()
        {
            InitializeComponent();
        }

        private void категорияBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.категорияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.лавка_игрDataSet);

        }

        private void Category_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "лавка_игрDataSet.Категория". При необходимости она может быть перемещена или удалена.
            this.категорияTableAdapter.Fill(this.лавка_игрDataSet.Категория);

            if (категорияDataGridView != null)
            {
                категорияDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (категорияDataGridView.Columns["id_категории"] != null)
                    категорияDataGridView.Columns["id_категории"].Visible = false;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (категорияDataGridView != null)
                    категорияDataGridView.EndEdit();

                foreach (DataRow row in лавка_игрDataSet.Категория.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        if (string.IsNullOrEmpty(row["наименование_категории"].ToString()))
                        {
                            MessageBox.Show("Заполните название категории", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                int rowsAffected = this.категорияTableAdapter.Update(this.лавка_игрDataSet.Категория);

                this.категорияTableAdapter.Fill(this.лавка_игрDataSet.Категория);

                MessageBox.Show($"Изменения успешно сохранены. Обработано записей: {rowsAffected}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDelCa_Click(object sender, EventArgs e)
        {
            if (категорияDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (лавка_игрDataSet.Категория.Rows.Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int categoryId = Convert.ToInt32(категорияDataGridView.CurrentRow.Cells[0].Value);

            DataRow[] linkedProducts = лавка_игрDataSet.Товар.Select($"id_категории = {categoryId}");
            if (linkedProducts.Length > 0)
            {
                MessageBox.Show($"Нельзя удалить эту категорию! К ней привязано {linkedProducts.Length} товаров.\n" +
                    "Сначала удалите или переназначьте товары из этой категории.",
                    "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow[] rowsToDelete = лавка_игрDataSet.Категория.Select($"id_категории = {categoryId}");

            if (rowsToDelete.Length == 0)
            {
                MessageBox.Show("Запись не найдена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow rowToDelete = rowsToDelete[0];
            string categoryName = rowToDelete["наименование_категории"].ToString();

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить категорию: {categoryName} (ID = {categoryId})?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    rowToDelete.Delete();

                    this.категорияTableAdapter.Update(this.лавка_игрDataSet.Категория);

                    this.категорияTableAdapter.Fill(this.лавка_игрDataSet.Категория);

                    категорияDataGridView.ClearSelection();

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

        private void buttonEditCa_Click(object sender, EventArgs e)
        {
            if (категорияDataGridView == null || категорияDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            категорияDataGridView.CurrentCell = категорияDataGridView.CurrentRow.Cells[1];
            категорияDataGridView.BeginEdit(true);

            MessageBox.Show("Измените название и сохраните изменения",
                "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonAddCa_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow newRow = лавка_игрDataSet.Категория.NewRow();
                newRow["наименование_категории"] = "Новая категория";

                лавка_игрDataSet.Категория.Rows.Add(newRow);

                if (категорияDataGridView != null && категорияDataGridView.Rows.Count > 0)
                {
                    категорияDataGridView.CurrentCell = категорияDataGridView.Rows[категорияDataGridView.Rows.Count - 1].Cells[1];
                    категорияDataGridView.BeginEdit(true);
                }

                MessageBox.Show("Введите название категории и сохраните изменения",
                    "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExportExcel_Click(object sender, EventArgs e)
        {
            ExcelExporter.ExportToExcelWithDialog(категорияDataGridView, "Список_категорий");
        }
    }
}
