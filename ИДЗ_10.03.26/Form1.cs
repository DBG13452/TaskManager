using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace ИДЗ_10._03._26
{
    public partial class Form1 : Form
    {
        private ManagerZadach ManagerZadach = null;
        private string currentFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "IDZ.json");

        public Form1()
        {
            InitializeComponent();
            ManagerZadach = new ManagerZadach();
        }
        private void SaveToJSON(string filePath)
        {
            List<Zadacha> list1 = ManagerZadach.GetAllTask();
            string a1 = JsonSerializer.Serialize(list1, new JsonSerializerOptions() { WriteIndented = true });
            File.WriteAllText(filePath, a1, System.Text.Encoding.UTF8);
        }
        private void Log(string message)
        {
            txtOutput.AppendText(message + "\n");
            txtOutput.ScrollToCaret();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e) //фильр по приоритету
        {
            Prioritet priority = (Prioritet)Enum.Parse(typeof(Prioritet), cmbPriority.SelectedItem.ToString());
            Log(ManagerZadach.LogMessage($"Приоритет: {priority}"));
            DisplayTasks(ManagerZadach.GetByPriority(priority));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Zadacha task = new Zadacha(
                    txtTitle.Text,
                    txtDescription.Text,
                    dtpDeadline.Value,
                    (Prioritet)Enum.Parse(typeof(Prioritet), cmbPriority.SelectedItem.ToString())
                );
                
                string result = ManagerZadach.AddTask(task); //добавление элемента через метод и проверки на дубликат
                Log(result);
                SaveToJSON(currentFilePath);
                ClearInputFields();
            }
            catch (Exception ex)
            {
                Log(ManagerZadach.LogMessage(ex.Message));
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                Log(ManagerZadach.LogMessage("Нужно ввести название задачи"));
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Хотите удалить задачу '{txtTitle.Text}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            Log(ManagerZadach.RemoveTask(txtTitle.Text.Trim(), result == DialogResult.Yes));
            SaveToJSON(currentFilePath);
            txtTitle.Clear();
        }

        private void btnShowAll_Click(object sender, EventArgs e) //вызов статистики
        {
            Log(ManagerZadach.LogMessage("Статистика"));
            var stats = ManagerZadach.GetPrioritetStats();
            foreach (var k in stats)
            {
                Log($"{k.Key}: {k.Value} задач");
            }
            Log($"Всего: {ManagerZadach.GetCount()}");
        }

        private void DisplayTasks(List<Zadacha> tasks)
        {
            if (tasks.Count == 0)
            {
                Log("Нет задач");
                return;
            }
            foreach (var t in tasks)
            {
                Log($"{t}");
            }
            Log($"Всего: {tasks.Count}");
        }

        private void DisplayTask(Zadacha task, string navigation)
        {
            if (task != null)
            {
                Log(ManagerZadach.LogMessage($"[{navigation}] Задача {ManagerZadach.GetCurrIndex() + 1} из {ManagerZadach.GetCount()}"));
                Log($"{task}");
            }
            else
            {
                Log(ManagerZadach.LogMessage("Список пуст"));
            }
        }
        private void ClearInputFields()
        {
            txtTitle.Clear();
            txtDescription.Clear();
            txtTitle.Focus();
        }

        private void btnNotCompleted_Click(object sender, EventArgs e)
        {
            Log(ManagerZadach.LogMessage("Невыполненные задачи"));
            DisplayTasks(ManagerZadach.GetNotComplete());
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            Log(ManagerZadach.LogMessage("Выполненные задачи"));
            DisplayTasks(ManagerZadach.GetComplete());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Log(ManagerZadach.LogMessage($"Поиск: '{txtSearch.Text}'"));
            DisplayTasks(ManagerZadach.SearchByTitle(txtSearch.Text.Trim()));
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            DisplayTask(ManagerZadach.GetFirst(), "Первая Задача");
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            DisplayTask(ManagerZadach.GetLast(), "Последняя");
        }

        private void btnPrevious_Click_1(object sender, EventArgs e)
        {
            DisplayTask(ManagerZadach.GetPosledniy(), "Предыдущая");
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            DisplayTask(ManagerZadach.GetNext(), "Следующая");
        }

        private void btnMarkCompleted_Click(object sender, EventArgs e)
        {
            Log(ManagerZadach.MarkComplete(txtTitle.Text.Trim()));
            SaveToJSON(currentFilePath);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Log(ManagerZadach.LogMessage("Все задачи"));
            DisplayTasks(ManagerZadach.GetAllTask());
        }

        private void button1_Click(object sender, EventArgs e) //сортировка по приоритету
        {
            Log(ManagerZadach.LogMessage("Сортировка по приоритету"));
            List<Zadacha> sorted = ManagerZadach.GetSortPrioritet();

            if (sorted == null || sorted.Count == 0)
            {
                Log("Нет задач");
                return;
            }

            foreach (var t in sorted) //вывод каждой задачи
            {
                Log($"{t}");
            }
            Log($"Всего: {sorted.Count}");
        }

        private void button5_Click(object sender, EventArgs e) //загрузка джсон
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog
                {
                    Filter = "JSON files (*.json)|*.json",
                    Title = "Выберите файл для загрузки",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                };

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string b1 = File.ReadAllText(ofd.FileName, System.Text.Encoding.UTF8);

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        ReadCommentHandling = JsonCommentHandling.Skip
                    };

                    List<Zadacha> loaded = JsonSerializer.Deserialize<List<Zadacha>>(b1, options);

                    ManagerZadach = new ManagerZadach();
                    foreach (var t in loaded)
                    {
                        ManagerZadach.AddTask(t);
                    }
                    currentFilePath = ofd.FileName;
                    if (ManagerZadach.GetCount() > 0)
                    {
                        int maxNum = 0;
                        foreach (var t in ManagerZadach.GetAllTask())
                        {
                            string numStr = t.Title.Replace("Задача", "");
                            if (int.TryParse(numStr, out int num))
                            {
                                if (num > maxNum) maxNum = num;
                            }
                        }
                        Zadacha.CountTask = maxNum;
                    }

                    Log(ManagerZadach.LogMessage($"Количество записей: {ManagerZadach.GetCount()}"));

                    Log("\nЗагруженные задачи");
                    foreach (var t in ManagerZadach.GetAllTask())
                    {
                        Log($"{t}");
                    }
                    currentFilePath = ofd.FileName;
                }
            }
            catch (Exception ex)
            {
                Log(ManagerZadach.LogMessage($"Ошибка загрузки: {ex.Message}"));
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Очистить все задачи?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            Log(ManagerZadach.ClearAll(result == DialogResult.Yes));
            SaveToJSON(currentFilePath);
        }
    }
}
