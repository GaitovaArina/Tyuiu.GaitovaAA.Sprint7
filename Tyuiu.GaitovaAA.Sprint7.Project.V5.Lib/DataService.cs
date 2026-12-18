using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Tyuiu.GaitovaAA.Sprint7.Project.V5.Lib
{
    public class DataService
    {
        // Загрузка данных из CSV (разделитель ';')
        public string[,] LoadFromCsv(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8)
                                 .Where(line => !string.IsNullOrWhiteSpace(line))
                                 .ToArray();

            if (lines.Length == 0) return new string[0, 0];

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;
            string[,] matrix = new string[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = j < parts.Length ? parts[j].Trim() : "";
                }
            }
            return matrix;
        }

        // Сохранение двумерного массива в CSV
        public void SaveToCsv(string path, string[,] data)
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            List<string> lines = new List<string>();

            for (int i = 0; i < rows; i++)
            {
                string[] rowItems = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowItems[j] = data[i, j] ?? "";
                }
                lines.Add(string.Join(";", rowItems));
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        // Статистика по числовому столбцу (2 - Количество на складе, 3 - Стоимость)
        public double[] GetColumnStatistics(string[,] data, int columnIndex)
        {
            List<double> values = new List<double>();
            int rows = data.GetLength(0);

            for (int i = 0; i < rows; i++)
            {
                if (double.TryParse(data[i, columnIndex], out double val))
                {
                    values.Add(val);
                }
            }

            if (values.Count == 0) return new double[] { 0, 0, 0, 0, 0 };

            double count = values.Count;
            double sum = Math.Round(values.Sum(), 2);
            double avg = Math.Round(values.Average(), 2);
            double min = Math.Round(values.Min(), 2);
            double max = Math.Round(values.Max(), 2);

            // Возвращает: [Количество, Сумма, Среднее, Мин, Макс]
            return new double[] { count, sum, avg, min, max };
        }

        // Поиск по ключевому слову во всех столбцах
        public string[,] SearchData(string[,] data, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return data;

            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            List<string[]> matchedRows = new List<string[]>();

            for (int i = 0; i < rows; i++)
            {
                bool match = false;
                for (int j = 0; j < cols; j++)
                {
                    if (data[i, j] != null && data[i, j].IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        match = true;
                        break;
                    }
                }
                if (match)
                {
                    string[] row = new string[cols];
                    for (int j = 0; j < cols; j++) row[j] = data[i, j];
                    matchedRows.Add(row);
                }
            }

            string[,] result = new string[matchedRows.Count, cols];
            for (int i = 0; i < matchedRows.Count; i++)
            {
                for (int j = 0; j < cols; j++) result[i, j] = matchedRows[i][j];
            }
            return result;
        }

        // Сортировка двумерного массива по указанному столбцу
        public string[,] SortData(string[,] data, int columnIndex, bool ascending)
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            if (rows <= 1) return data;

            List<string[]> rowList = new List<string[]>();
            for (int i = 0; i < rows; i++)
            {
                string[] row = new string[cols];
                for (int j = 0; j < cols; j++) row[j] = data[i, j];
                rowList.Add(row);
            }

            // Проверяем, является ли столбец числовым
            bool isNumeric = rowList.All(r => double.TryParse(r[columnIndex], out _));

            if (isNumeric)
            {
                rowList = ascending
                    ? rowList.OrderBy(r => double.Parse(r[columnIndex])).ToList()
                    : rowList.OrderByDescending(r => double.Parse(r[columnIndex])).ToList();
            }
            else
            {
                rowList = ascending
                    ? rowList.OrderBy(r => r[columnIndex]).ToList()
                    : rowList.OrderByDescending(r => r[columnIndex]).ToList();
            }

            string[,] sortedMatrix = new string[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++) sortedMatrix[i, j] = rowList[i][j];
            }
            return sortedMatrix;
        }
    }
}
