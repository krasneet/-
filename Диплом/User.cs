using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Диплом
{
    public partial class User : Form
    {
        private bool isEditing = false;
        private int editingProductId = 0;

        public User()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "лавка_игрDataSet.Товар". При необходимости она может быть перемещена или удалена.
            this.товарTableAdapter.Fill(this.лавка_игрDataSet.Товар);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dataGridView1.Columns["id_товара"] != null)
                dataGridView1.Columns["id_товара"].Visible = false;

        }

        private void buttonAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow newRow = лавка_игрDataSet.Товар.NewRow();

                newRow["артикул"] = "Новый";
                newRow["наименование"] = "Новый товар";
                newRow["id_категории"] = 1;
                newRow["id_поставщика"] = DBNull.Value;
                newRow["цена_закупки"] = 0;
                newRow["цена_продажи"] = 0;
                newRow["количество"] = 0;
                newRow["описание"] = "";
                newRow["дата_создания"] = DateTime.Now;
                newRow["дата_обновления"] = DateTime.Now;

                лавка_игрDataSet.Товар.Rows.Add(newRow);

                dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[1];
                dataGridView1.BeginEdit(true);

                MessageBox.Show("Введите данные и сохраните изменения через кнопку Сохранить",
                    "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEditUser_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView1.CurrentCell = dataGridView1.CurrentRow.Cells[1];
            dataGridView1.BeginEdit(true);

            MessageBox.Show("Измените данные и сохраните изменения через кнопку Сохранить",
                "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonDelUser_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (лавка_игрDataSet.Товар.Rows.Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            DataRow[] rowsToDelete = лавка_игрDataSet.Товар.Select($"id_товара = {productId}");

            if (rowsToDelete.Length == 0)
            {
                MessageBox.Show("Запись не найдена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow rowToDelete = rowsToDelete[0];
            string productName = rowToDelete["наименование"].ToString();

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить товар: {productName} (ID = {productId})?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    rowToDelete.Delete();

                    this.товарTableAdapter.Update(this.лавка_игрDataSet.Товар);

                    this.товарTableAdapter.Fill(this.лавка_игрDataSet.Товар);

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

                foreach (DataRow row in лавка_игрDataSet.Товар.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        if (string.IsNullOrEmpty(row["артикул"].ToString()))
                        {
                            MessageBox.Show("Заполните поле Артикул", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (string.IsNullOrEmpty(row["наименование"].ToString()))
                        {
                            MessageBox.Show("Заполните поле Наименование", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (row["id_категории"] == DBNull.Value || Convert.ToInt32(row["id_категории"]) == 0)
                        {
                            MessageBox.Show("Выберите категорию", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                int rowsAffected = this.товарTableAdapter.Update(this.лавка_игрDataSet.Товар);

                this.товарTableAdapter.Fill(this.лавка_игрDataSet.Товар);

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
            ExcelExporter.ExportToExcelWithDialog(dataGridView1, "Список_товаров");
        }
    }
}
