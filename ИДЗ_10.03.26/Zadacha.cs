using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace ИДЗ_10._03._26
{
    public enum Prioritet //описание приоритетности задач через енум
    {
        Максимальный = 1,
        Высокий = 2,
        Средний = 3,
        Низкий = 4
    }

    public class Zadacha : IComparable<Zadacha> //закрытые поля
    {
        string title = ""; //название
        string description = ""; //описание
        DateTime deadline; //срок выполнения
        Prioritet prioritet; //приоритет задачи
        bool isCompleted; //статус выполнения задачи
        public static int CountTask { get; set; } = 0; //счетчик количества задач

        //свойства для полей
        public string Title
        {
            get { return title; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length >= 3)
                    title = value.Trim();
                else
                    throw new ArgumentException("Минимальное название от 3 символов");
            }
        }
        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public DateTime DeadLine //запрет на установку срока в прошлом времени
        {
            get { return deadline; }
            set { deadline = (value < DateTime.Now) ? DateTime.Now.AddDays(1) : value; }
        }

        public Prioritet Prioritet
        {
            get { return prioritet; }
            set { prioritet = value; }
        }
        public bool IsCompleted
        {
            get { return isCompleted; }
            set { isCompleted = value; }
        }

        //констркутор
        public Zadacha()
        {
            CountTask++;
            Set();
        }
        public Zadacha(string title, string description, DateTime deadline, Prioritet priority)
        {
            CountTask++;
            Title = title;
            Description = description;
            DeadLine = deadline;
            Prioritet = priority;
            isCompleted = false;
        }
        public void Set()
        {
            Random R = new Random();
            Thread.Sleep(3);
            title = "Задача" + CountTask.ToString("D3");
            description = "Описание задачи " + CountTask;
            Array values = Enum.GetValues(typeof(Prioritet));
            prioritet = (Prioritet)values.GetValue(R.Next(values.Length));
            deadline = DateTime.Now.AddDays(R.Next(1, 30)); //дает случайный день от 1 до 30
        }

        public override string ToString() //перегрузка tostring
        {
            string status = isCompleted ? "Выполнена" : "В работе";
            return $"{title} | Приоритет: {prioritet} | Срок: {deadline:dd:MM:yyyy} | Статус: {status} | Описание: {description}";
        }

        //сортировка по приоритету
        public int CompareTo(Zadacha other)
        {
            if (Prioritet == other.prioritet) return 0; //если равны то порядок не меняется
            if (Prioritet > other.prioritet) return 1; //первый элемент идет после второго
            return -1; //первый будет идти перед вторым
        }

        

        //проверка задачи на одинаковую задачу
        public bool isDublicate(Zadacha other)
        {
            return Title.Equals(other.title, StringComparison.OrdinalIgnoreCase) && DeadLine == other.deadline; //если название и срок одинаковый - значит дубликат
        }
    }
}
