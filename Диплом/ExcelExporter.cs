using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Диплом
{
    public static class ExcelExporter
    {
        public static bool ExportToExcel(DataGridView dataGridView, string sheetName = "Данные", string title = "Отчет")
        {
            if (dataGridView == null || dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = workbook.ActiveSheet;

                worksheet.Name = sheetName;

                worksheet.Cells[1, 1] = title;
                Excel.Range titleRange = worksheet.Range["A1", $"A{dataGridView.Columns.Count}"];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                int startRow = 3; 

                int visibleColumnIndex = 1;
                for (int i = 0; i < dataGridView.Columns.Count; i++)
                {
                    if (dataGridView.Columns[i].Visible)
                    {
                        worksheet.Cells[startRow, visibleColumnIndex] = dataGridView.Columns[i].HeaderText;
                        visibleColumnIndex++;
                    }
                }

                int currentRow = startRow + 1;
                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    if (dataGridView.Rows[i].IsNewRow) continue;

                    visibleColumnIndex = 1;
                    for (int j = 0; j < dataGridView.Columns.Count; j++)
                    {
                        if (dataGridView.Columns[j].Visible)
                        {
                            object value = dataGridView.Rows[i].Cells[j].Value;
                            worksheet.Cells[currentRow, visibleColumnIndex] = value?.ToString() ?? "";
                            visibleColumnIndex++;
                        }
                    }
                    currentRow++;
                }

                Excel.Range headerRange = worksheet.Range[$"A{startRow}", GetColumnLetter(visibleColumnIndex - 1) + startRow];
                headerRange.Font.Bold = true;
                headerRange.Interior.Color = System.Drawing.Color.LightGray;
                headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                worksheet.Columns.AutoFit();

                excelApp.Visible = true;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public static bool ExportToExcel(DataTable dataTable, string sheetName = "Данные", string title = "Отчет")
        {
            if (dataTable == null || dataTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = workbook.ActiveSheet;

                worksheet.Name = sheetName;

                worksheet.Cells[1, 1] = title;
                Excel.Range titleRange = worksheet.Range["A1", $"A{dataTable.Columns.Count}"];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                int startRow = 3;

                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    worksheet.Cells[startRow, i + 1] = dataTable.Columns[i].ColumnName;
                }

                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    for (int j = 0; j < dataTable.Columns.Count; j++)
                    {
                        worksheet.Cells[startRow + 1 + i, j + 1] = dataTable.Rows[i][j]?.ToString() ?? "";
                    }
                }

                Excel.Range headerRange = worksheet.Range[$"A{startRow}", GetColumnLetter(dataTable.Columns.Count) + startRow];
                headerRange.Font.Bold = true;
                headerRange.Interior.Color = System.Drawing.Color.LightGray;

                worksheet.Columns.AutoFit();
                excelApp.Visible = true;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public static bool ExportToExcelWithDialog(DataGridView dataGridView, string defaultFileName = "Отчет")
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*";
            saveDialog.FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            saveDialog.Title = "Сохранить отчет в Excel";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                return ExportToExcel(dataGridView, System.IO.Path.GetFileNameWithoutExtension(saveDialog.FileName), defaultFileName);
            }
            return false;
        }

        public static bool ExportToExcelWithDialog(DataTable dataTable, string defaultFileName = "Отчет")
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*";
            saveDialog.FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            saveDialog.Title = "Сохранить отчет в Excel";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                return ExportToExcel(dataTable, System.IO.Path.GetFileNameWithoutExtension(saveDialog.FileName), defaultFileName);
            }
            return false;
        }

        private static string GetColumnLetter(int columnNumber)
        {
            string result = "";
            while (columnNumber > 0)
            {
                columnNumber--;
                result = (char)('A' + columnNumber % 26) + result;
                columnNumber /= 26;
            }
            return result;
        }
    }
}
