using System;

namespace Lab4_Version1
{
    public class ConferenceObject
    {
        // Спільні закриті поля для обох сутностей (з таблиці 4.11.1)
        private int _id;
        private string _name;
        private string _status;
        private DateTime _date;

        // protected забороняє створювати об'єкт цього класу безпосередньо, але дозволяє успадкування
        protected ConferenceObject(int id, string name, string status, DateTime date)
        {
            _id = id;
            _name = name;
            _status = status;
            _date = date;
        }

        // Властивості-аксесори для доступу до полів
        public int Id { get => _id; set => _id = value; }
        public string Name { get => _name; set => _name = value; }
        public string Status { get => _status; set => _status = value; }
        public DateTime Date { get => _date; set => _date = value; }

        // Базові операції з таблиці
        public virtual void UpdateStatus(string newStatus)
        {
            Status = newStatus;
            Console.WriteLine($"[Система] Статус '{Name}' оновлено на: {Status}");
        }

        public virtual bool CheckCriteria()
        {
            return true;
        }

        public virtual void InitiateCommunication()
        {
            Console.WriteLine($"[Система] Ініційовано комунікацію з '{Name}'.");
        }
    }
}