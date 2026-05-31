using System;

namespace Lab4_Version1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Service service = new Service();

            service.PrintMessage("=== СИСТЕМА УПРАВЛІННЯ КОНФЕРЕНЦІЄЮ (ВЕРСІЯ 1) ===");

            string[] topics = { "штучний інтелект", "програмування", "кібербезпека", "c#" };

            Conference conference = new Conference(
                id: 101,
                name: "ІТ Інновації 2026",
                status: "активна",
                date: new DateTime(2026, 5, 20),
                location: "Київ",
                topics: topics,
                deadline: new DateTime(2026, 6, 15)
            );

            service.PrintMessage("\n--- Введення даних автора ---");
            string firstName = service.ReadString("Введіть ім'я");
            string lastName = service.ReadString("Введіть прізвище");
            string degree = service.ReadString("Науковий ступінь (Бакалавр/Магістр)");
            string status = service.ReadString("Статус (Студент/Аспірант/Викладач)");
            string paperTopic = service.ReadString("Тема доповіді");
            int paperPages = service.ReadInt("Кількість сторінок");

            string fullName = $"{firstName} {lastName}";

            Author author = new Author(
                id: 1,
                fullName: fullName,
                status: status,
                submissionDate: DateTime.Now,
                degree: degree,
                paperTopic: paperTopic,
                paperPages: paperPages
            );

            service.PrintMessage("\n--- Обробка заявки ---");

            // Автор просто подає доповідь (без перевірки дедлайну тут)
            author.SubmitPaper(service);

            // ЗАУВАЖЕННЯ 1: Об'єднано вкладені if за допомогою &&
            // ЗАУВАЖЕННЯ 3: Перевірка дедлайну тепер відбувається всередині ReceivePaper
            if (conference.RegisterParticipant(author, service) &&
                conference.ReceivePaper(author, service))
            {
                author.MakeCorrections(service);

                bool reviewResult = conference.ReviewPaper(author, service);
                author.ReceiveReview(reviewResult, service);

                conference.AcceptPaper(author, reviewResult, service);
                conference.PrintPaper(author, reviewResult, service);

                if (reviewResult)
                {
                    double fee = author.CalculateFee();
                    service.PrintMessage($"\n[Квитанція] До сплати за участь: {fee} грн.");
                    service.WriteToFile($"Учасник {author.Name} допущений. Сплачено: {fee} грн.");
                }
            }

            service.PrintMessage("\nРоботу програми завершено.");
        }
    }
}