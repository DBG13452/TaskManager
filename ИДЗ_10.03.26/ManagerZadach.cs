using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace ИДЗ_10._03._26
{
    public class ManagerZadach
    {
        private List<Zadacha> tasks;
        private int currentIndex;

        //конструктор
        public ManagerZadach()
        {
            tasks = new List<Zadacha>();
            currentIndex = -1; //-1 потому что список должен быть пустой, а индекс 0 показывает что в списке что то есть
        }
        //вывод задачи в виде даты и самой задачи (вся инфа в виде время: операция)
        public string LogMessage(string operation)
        {
            return $"[{DateTime.Now:HH:mm:ss}] {operation}";
        }

        //добавление задачи с проверкой на дубликат
        public string AddTask(Zadacha zadach)
        {
            try
            {
                // Проверка на дубликат (одинаковое название + одинаковый срок)
                foreach (var t in tasks)
                {
                    if (t.isDublicate(zadach))
                    {
                        return LogMessage($"Ошибка: Задача '{zadach.Title}' с таким сроком уже существует");
                    }
                }

                tasks.Add(zadach);
                return LogMessage($"Добавлена задача: {zadach.Title}");
            }
            catch (Exception ex)
            {
                return LogMessage(ex.Message);
            }
        }
        //удаление задачи с подтверждением
        public string RemoveTask(string title, bool confirmed)
        {
            try
            {
                if (!confirmed) //получаем разрешение пользователя
                {
                    return LogMessage($"Удаление задачи {title} отменено пользователем");
                }
                Zadacha task = null;
                foreach (var t in tasks) //находим нужное название
                {
                    if (t.Title == title)
                    {
                        task = t;
                        break;
                    }
                }
                if (task != null) //если задача была найдена тогда удаляем ее 
                {
                    tasks.Remove(task);
                    return LogMessage($"Удалена задача: {title}");
                }
                return LogMessage($"Задача '{title}' не найдена");
            }
            catch ( Exception ex ) { return  LogMessage(ex.Message); }
        }

        //фильтр по приоритету задачи
        public List<Zadacha> GetByPriority(Prioritet priority)
        {
            List<Zadacha> result = new List<Zadacha>();
            foreach (var task in tasks)
            {
                if (task.Prioritet == priority)
                {
                    result.Add(task);
                }
            }
            return result;
        }

        //невыполненные задачи
        public List<Zadacha> GetNotComplete()
        {
            List<Zadacha> result = new List<Zadacha>(); 
            foreach(var task in tasks)
            {
                if (!task.IsCompleted)
                {
                    result.Add(task);
                }
            }
            return result;
        }

        //выполненые задачи 
        public List<Zadacha> GetComplete()
        {
            List<Zadacha > result = new List<Zadacha>();
            foreach (var task in tasks)
            {
                if (task.IsCompleted)
                {
                    result.Add(task);
                }
            }
            return result;
        }

        //вывести все задачи 
        public List<Zadacha> GetAllTask()
        {
            return new List<Zadacha>(tasks);
        }

        //поиск по названию
        public List<Zadacha> SearchByTitle(string searchTitle)
        {
            List<Zadacha> result = new List<Zadacha>(); //создаю список куда будут идти результаты поиска
            foreach (var task in tasks)
            {
                if (task.Title.Contains(searchTitle)) //если подстрока встречается в том что написал пользователь
                {
                    result.Add(task); //добавляем в список
                }
            }
            return result;
        }

        //ПЕРЕМЕЩЕНИЕ ПО КОЛЛЕКЦИИ ЗАДАЧ
        //получение первого задания
        public Zadacha GetFirst()
        {
            if (tasks.Count == 0) return null;
            currentIndex = 0;
            return tasks[currentIndex];
        }

        //получение предыдущей задачи
        public Zadacha GetPosledniy()
        {
            if (tasks.Count == 0) return null;
            if (currentIndex > 0)
            {
                currentIndex--;
            }
            return tasks[currentIndex];
        }

        //перейти к следующей задаче
        public Zadacha GetNext()
        {
            if (tasks.Count == 0) return null;
            if ( currentIndex < tasks.Count - 1 )
            {
                currentIndex++;
            }
            return tasks[currentIndex];
        }

        //переход к последней задаче
        public Zadacha GetLast()
        {
            if (tasks.Count == 0) return null;
            currentIndex = tasks.Count - 1;
            return tasks[currentIndex];
        }

        public int GetCurrIndex() { return currentIndex; }
        public int GetCount() { return tasks.Count; }

        //отметить задачу как выполненную
        public string MarkComplete(string title)
        {
            try
            {
                Zadacha task = null;
                foreach (Zadacha t in tasks)
                {
                    if (t.Title == title) //находим нужное название
                    {
                        task = t;
                        break;
                    }
                }
                if (task != null)
                {
                    task.IsCompleted = true; //если нашли такую задачу тогда меняем статус выполенненой на тру
                    return LogMessage($"Задача {title} выполнена");
                }
                return LogMessage($"Задача не найдена");
            }
            catch (Exception ex)
            {
                return LogMessage(ex.Message);
            }
        }

        //сортировка по приоритету
        public List<Zadacha> GetSortPrioritet()
        {
            List<Zadacha> list = new List<Zadacha>(tasks);
            list.Sort(); //использует IComparable (CompareTo Сортирует от наивысшего приоритета к наименьшему (1 - 2 - 3 - ...)
            return list;
        }

        //вывод статистики (показывает кол-во задач для каждого уровня приоритета)
        public Dictionary<Prioritet, int> GetPrioritetStats()
        {
            Dictionary<Prioritet, int> stats = new Dictionary<Prioritet, int>();
            foreach (var priority in Enum.GetValues(typeof(Prioritet))) //сначала все приоритеты имеют 0 задач
            {
                stats.Add((Prioritet)priority, 0);
            }
            foreach (var task in tasks)
            {
                if (stats.ContainsKey(task.Prioritet)) //есть ли задачи с таким приоритетом
                {
                    stats[task.Prioritet]++; 
                }
                else
                {
                    stats.Add(task.Prioritet, 1);
                }
            }
            return stats;
        }

        //очистка всех задач
        public string ClearAll(bool confirmed)
        {
            if (!confirmed)
            {
                return LogMessage("Очистить нельзя");
            }
            int count = tasks.Count;
            tasks.Clear();
            currentIndex = -1;
            return LogMessage($"Удалено задач {count}");
        }
    }
}
