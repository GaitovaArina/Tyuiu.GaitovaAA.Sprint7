using Tyuiu.GaitovaAA.Sprint7.Project.V5.Lib;

namespace Tyuiu.GaitovaAA.Sprint7.Project.V5
{
    public partial class FormMain : Form
    {
        private DataService ds_GAA = new DataService();
        private string[,] fullDataCache_GAA = new string[0, 8];

        public FormMain()
        {
            InitializeComponent();

            toolStripButtonOpenFile_GAA.Click += OpenCsv_Click_GAA;
            toolStripButtonSaveFile_GAA.Click += SaveCsv_Click_GAA;
            toolStripButtonAddRow_GAA.Click += AddRow_Click_GAA;
            toolStripButtonDeleteRow_GAA.Click += DeleteRow_Click_GAA;
            toolStripButtonAbout_GAA.Click += About_Click_GAA;
            toolStripButtonGuide_GAA.Click += Guide_Click_GAA;


            toolStripMenuItemOpen_GAA.Click += OpenCsv_Click_GAA;
            toolStripMenuItemSave_GAA.Click += SaveCsv_Click_GAA;
            toolStripMenuItemExit_GAA.Click += (s, e) => this.Close();
            toolStripMenuItemAbout_GAA.Click += About_Click_GAA;
            toolStripMenuItemGuide_GAA.Click += Guide_Click_GAA;


            buttonExecuteSearch_GAA.Click += Search_Click_GAA;
            buttonResetFilter_GAA.Click += Reset_Click_GAA;


            if (comboBoxSortColumn_GAA.Items.Count > 0)
            {
                comboBoxSortColumn_GAA.SelectedIndex = 0;
            }
            buttonSortAsc_GAA.Click += (s, e) => ExecuteSort_GAA(true);
            buttonSortDesc_GAA.Click += (s, e) => ExecuteSort_GAA(false);


            dataGridViewWholesale_GAA.CellValueChanged += (s, e) => UpdateAnalytics_GAA();
            pictureBoxStockChart_GAA.Paint += DrawHistogram_Paint_GAA;


            LoadDemoData_GAA();
        }

        private void LoadDemoData_GAA()
        {
            fullDataCache_GAA = new string[,]
            {
                { "1001", "Сахар-песок", "150", "68.50", "Мешок 50 кг", "№12 Иванов И.И.", "2026-12-20", "200" },
                { "1002", "Мука пшеничная", "240", "45.00", "Высший сорт", "№05 Петров А.В.", "2026-12-22", "300" },
                { "1003", "Масло подсолнечное", "95", "115.00", "Рафинированное 1л", "№18 Сидорова Е.Н.", "2026-12-25", "120" },
                { "1004", "Крупа гречневая", "180", "82.00", "Ядрица 1 сорт", "№12 Иванов И.И.", "2026-12-28", "250" }
            };
            FillGrid_GAA(fullDataCache_GAA);
        }

        private void FillGrid_GAA(string[,] matrix)
        {
            dataGridViewWholesale_GAA.Rows.Clear();
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                object[] rowValues = new object[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowValues[j] = matrix[i, j];
                }
                dataGridViewWholesale_GAA.Rows.Add(rowValues);
            }
            UpdateAnalytics_GAA();
        }

        private string[,] ReadGridToMatrix_GAA()
        {
            int rows = dataGridViewWholesale_GAA.Rows.Count;
            if (dataGridViewWholesale_GAA.AllowUserToAddRows) rows--;
            int cols = 8;

            string[,] matrix = new string[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = dataGridViewWholesale_GAA.Rows[i].Cells[j].Value?.ToString() ?? "";
                }
            }
            return matrix;
        }

        private void OpenCsv_Click_GAA(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd_GAA = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*" })
            {
                if (ofd_GAA.ShowDialog() == DialogResult.OK)
                {
                    fullDataCache_GAA = ds_GAA.LoadFromCsv(ofd_GAA.FileName);
                    FillGrid_GAA(fullDataCache_GAA);
                }
            }
        }

        private void SaveCsv_Click_GAA(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd_GAA = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = "WholesaleBase_GAA.csv" })
            {
                if (sfd_GAA.ShowDialog() == DialogResult.OK)
                {
                    fullDataCache_GAA = ReadGridToMatrix_GAA();
                    ds_GAA.SaveToCsv(sfd_GAA.FileName, fullDataCache_GAA);
                    MessageBox.Show("Данные успешно сохранены в CSV!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void AddRow_Click_GAA(object sender, EventArgs e)
        {
            dataGridViewWholesale_GAA.Rows.Add("1005", "Новый товар", "50", "100.00", "Описание", "№01 Поставщик", "2026-12-30", "100");
            fullDataCache_GAA = ReadGridToMatrix_GAA();
            UpdateAnalytics_GAA();
        }

        private void DeleteRow_Click_GAA(object sender, EventArgs e)
        {
            if (dataGridViewWholesale_GAA.CurrentRow != null && !dataGridViewWholesale_GAA.CurrentRow.IsNewRow)
            {
                dataGridViewWholesale_GAA.Rows.Remove(dataGridViewWholesale_GAA.CurrentRow);
                fullDataCache_GAA = ReadGridToMatrix_GAA();
                UpdateAnalytics_GAA();
            }
        }

        private void Search_Click_GAA(object sender, EventArgs e)
        {
            string[,] filtered = ds_GAA.SearchData(fullDataCache_GAA, textBoxSearchQuery_GAA.Text);
            FillGrid_GAA(filtered);
        }

        private void Reset_Click_GAA(object sender, EventArgs e)
        {
            textBoxSearchQuery_GAA.Clear();
            FillGrid_GAA(fullDataCache_GAA);
        }

        private void ExecuteSort_GAA(bool ascending)
        {
            int columnIndex = 2;

            switch (comboBoxSortColumn_GAA.SelectedIndex)
            {
                case 0: columnIndex = 2; break;
                case 1: columnIndex = 3; break;
                case 2: columnIndex = 1; break;
            }

            string[,] currentData = ReadGridToMatrix_GAA();
            string[,] sortedData = ds_GAA.SortData(currentData, columnIndex, ascending);
            FillGrid_GAA(sortedData);
        }

        private void UpdateAnalytics_GAA()
        {
            string[,] currentData = ReadGridToMatrix_GAA();
            double[] qtyStats = ds_GAA.GetColumnStatistics(currentData, 2);
            double[] priceStats = ds_GAA.GetColumnStatistics(currentData, 3);

            textBoxOutputStats_GAA.Text =
                $"Позиций в таблице: {qtyStats[0]}\r\n" +
                $"Общий остаток на складе: {qtyStats[1]} ед. (Мин: {qtyStats[3]}, Макс: {qtyStats[4]})\r\n" +
                $"Средний остаток: {qtyStats[2]} ед.\r\n" +
                $"Средняя цена товара: {priceStats[2]} руб. (Мин: {priceStats[3]}, Макс: {priceStats[4]})";

            pictureBoxStockChart_GAA.Invalidate();
        }

        private void DrawHistogram_Paint_GAA(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            string[,] data = ReadGridToMatrix_GAA();
            int rows = data.GetLength(0);
            if (rows == 0) return;

            double maxVal = 1;
            for (int i = 0; i < rows; i++)
            {
                if (double.TryParse(data[i, 2], out double v) && v > maxVal) maxVal = v;
            }

            int padding = 35;
            int chartWidth = pictureBoxStockChart_GAA.Width - padding * 2;
            int chartHeight = pictureBoxStockChart_GAA.Height - padding * 2;
            if (chartWidth <= 0 || chartHeight <= 0) return;

            int barWidth = Math.Max(15, (chartWidth / rows) - 15);
            Font font = new Font("Segoe UI", 8);

            for (int i = 0; i < rows; i++)
            {
                double.TryParse(data[i, 2], out double val);
                int barHeight = (int)((val / maxVal) * chartHeight);
                int x = padding + i * (barWidth + 15);
                int y = padding + (chartHeight - barHeight);

                g.FillRectangle(Brushes.SteelBlue, x, y, barWidth, barHeight);
                g.DrawRectangle(Pens.DarkSlateBlue, x, y, barWidth, barHeight);


                g.DrawString(val.ToString(), font, Brushes.Black, x, y - 15);
                string name = data[i, 1].Length > 8 ? data[i, 1].Substring(0, 8) + ".." : data[i, 1];
                g.DrawString(name, font, Brushes.Black, x, padding + chartHeight + 5);
            }
        }

        private void About_Click_GAA(object sender, EventArgs e)
        {
            using (FormAbout_GAA formAbout = new FormAbout_GAA())
            {
                formAbout.ShowDialog(this);
            }
        }

        private void Guide_Click_GAA(object sender, EventArgs e)
        {
            using (FormGuide_GAA formGuide = new FormGuide_GAA())
            {
                formGuide.ShowDialog(this);
            }
        }

        private void buttonSortAsc_GAA_Click(object sender, EventArgs e)
        {

        }
    }
}