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
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
        }

        private void пользовательBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.пользовательBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.лавка_игрDataSet);

        }

        private void Users_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "лавка_игрDataSet.Пользователь". При необходимости она может быть перемещена или удалена.
            this.пользовательTableAdapter.Fill(this.лавка_игрDataSet.Пользователь);

            пользовательDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (пользовательDataGridView.Columns["id_пользователя"] != null)
                пользовательDataGridView.Columns["id_пользователя"].Visible = false;

            if (пользовательDataGridView.Columns["хеш_пароля"] != null)
                пользовательDataGridView.Columns["хеш_пароля"].Visible = false;
        }

        private void пользовательDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                пользовательDataGridView.EndEdit();

                foreach (DataRow row in лавка_игрDataSet.Пользователь.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        if (string.IsNullOrEmpty(row["логин"].ToString()))
                        {
                            MessageBox.Show("Заполните поле Логин", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (string.IsNullOrEmpty(row["фио"].ToString()))
                        {
                            MessageBox.Show("Заполните поле ФИО", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (row["id_роли"] == DBNull.Value || Convert.ToInt32(row["id_роли"]) == 0)
                        {
                            MessageBox.Show("Выберите роль", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                int rowsAffected = this.пользовательTableAdapter.Update(this.лавка_игрDataSet.Пользователь);

                this.пользовательTableAdapter.Fill(this.лавка_игрDataSet.Пользователь);

                MessageBox.Show($"Изменения успешно сохранены. Обработано записей: {rowsAffected}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDelUs_Click(object sender, EventArgs e)
        {
            if (пользовательDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (лавка_игрDataSet.Пользователь.Rows.Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(пользовательDataGridView.CurrentRow.Cells[0].Value);

            DataRow[] rowsToDelete = лавка_игрDataSet.Пользователь.Select($"id_пользователя = {userId}");

            if (rowsToDelete.Length == 0)
            {
                MessageBox.Show("Запись не найдена!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow rowToDelete = rowsToDelete[0];
            string userFullName = rowToDelete["фио"].ToString();
            string userLogin = rowToDelete["логин"].ToString();

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить пользователя: {userFullName} (Логин: {userLogin})?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    rowToDelete.Delete();

                    this.пользовательTableAdapter.Update(this.лавка_игрDataSet.Пользователь);

                    this.пользовательTableAdapter.Fill(this.лавка_игрDataSet.Пользователь);

                    пользовательDataGridView.ClearSelection();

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

        private void buttonEditUs_Click(object sender, EventArgs e)
        {
            if (пользовательDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            пользовательDataGridView.CurrentCell = пользовательDataGridView.CurrentRow.Cells[1];
            пользовательDataGridView.BeginEdit(true);

            MessageBox.Show("Измените данные и сохраните изменения через кнопку Сохранить",
                "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private bool IsPasswordStrong(string password)
        {
            if (password.Length < 3) return false;
            if (!password.Any(char.IsUpper)) return false;
            if (!password.Any(char.IsLower)) return false;
            if (!password.Any(char.IsDigit)) return false;
            if (!password.Any(ch => !char.IsLetterOrDigit(ch))) return false;
            return true;
        }

        private void buttonAddUs_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Заполните поле Пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsPasswordStrong(textBoxPassword.Text))
            {
                MessageBox.Show("Пароль должен содержать не менее 3 символов,\n" +
                    "заглавную букву, строчную букву, цифру и спецсимвол",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataRow newRow = лавка_игрDataSet.Пользователь.NewRow();

                newRow["логин"] = "новый логин";
                newRow["хеш_пароля"] = SHA256Builder.ConvertToHash(textBoxPassword.Text);
                newRow["фио"] = "Новый пользователь";
                newRow["id_роли"] = 2;
                newRow["активен"] = true;
                newRow["дата_создания"] = DateTime.Now;

                лавка_игрDataSet.Пользователь.Rows.Add(newRow);

                this.пользовательTableAdapter.Update(this.лавка_игрDataSet.Пользователь);

                this.пользовательTableAdapter.Fill(this.лавка_игрDataSet.Пользователь);

                MessageBox.Show("Пользователь успешно добавлен", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExportExcel_Click(object sender, EventArgs e)
        {
            ExcelExporter.ExportToExcelWithDialog(пользовательDataGridView, "Список_пользователей");
        }
    }
}
