using System.IO;
using Tyuiu.GaitovaAA.Sprint7.Project.V5.Lib;

namespace Tyuiu.GaitovaAA.Sprint7.Project.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetColumnStatistics()
        {
            DataService ds = new DataService();
            string[,] testData = new string[,]
            {
                { "101", "Сахар", "50", "65.5", "Мешок 50кг", "Иванов И.И.", "2026-12-20", "100" },
                { "102", "Мука", "30", "45.0", "Высший сорт", "Петров П.П.", "2026-12-25", "200" }
            };

            // Проверяем статистику по столбцу 2 (Количество на складе: 50 и 30)
            double[] stats = ds.GetColumnStatistics(testData, 2);

            Assert.AreEqual(2, stats[0]);   // Количество записей
            Assert.AreEqual(80, stats[1]);  // Сумма
            Assert.AreEqual(40, stats[2]);  // Среднее
            Assert.AreEqual(30, stats[3]);  // Минимум
            Assert.AreEqual(50, stats[4]);  // Максимум
        }

        [TestMethod]
        public void ValidSaveAndLoadCsv()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "test_wholesale_GAA.csv");
            string[,] data =
            {
                { "101", "Чай", "10", "120", "Черный", "Сидоров С.С.", "2026-12-30", "50" }
            };

            ds.SaveToCsv(path, data);
            string[,] loaded = ds.LoadFromCsv(path);

            Assert.AreEqual("Чай", loaded[0, 1]);
            File.Delete(path);
        }

        [TestMethod]
        public void ValidSearchData()
        {
            DataService ds = new DataService();
            string[,] testData = new string[,]
            {
                { "101", "Сахар", "50", "65.5", "Мешок 50кг", "Иванов И.И.", "2026-12-20", "100" },
                { "102", "Мука", "30", "45.0", "Высший сорт", "Петров П.П.", "2026-12-25", "200" }
            };

            string[,] result = ds.SearchData(testData, "Мука");

            Assert.AreEqual(1, result.GetLength(0));
            Assert.AreEqual("102", result[0, 0]);
        }

        [TestMethod]
        public void ValidSortData()
        {
            DataService ds = new DataService();
            string[,] testData = new string[,]
            {
                { "101", "Сахар", "50", "65.5", "Мешок", "Иванов", "2026-12-20", "100" },
                { "102", "Мука", "30", "45.0", "Сорт 1", "Петров", "2026-12-25", "200" }
            };

            // Сортируем по возрастанию цены (индекс столбца 3)
            string[,] sortedAsc = ds.SortData(testData, 3, true);
            Assert.AreEqual("Мука", sortedAsc[0, 1]);

            // Сортируем по убыванию остатка (индекс столбца 2)
            string[,] sortedDesc = ds.SortData(testData, 2, false);
            Assert.AreEqual("Сахар", sortedDesc[0, 1]);
        }
    }
}
