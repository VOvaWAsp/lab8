using System;
using System.Text;
using System.Linq;
using EmploymentCenter.Domain;

namespace EmploymentCenter.ConsoleUI
{
    class Program
    {
        static EmploymentManager manager = new EmploymentManager();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЦЕНТР ЗАЙНЯТОСТІ: ГОЛОВНЕ МЕНЮ ===");
                Console.WriteLine("1. Управління вакансіями та резюме");
                Console.WriteLine("2. Управління безробітними");
                Console.WriteLine("3. Управління фірмами-замовниками");
                Console.WriteLine("4. Пошук");
                Console.WriteLine("0. Вихід");
                Console.Write("\nВибір: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": VacancyResumeMenu(); break;
                    case "2": UnemployedMenu(); break;
                    case "3": CompanyMenu(); break;
                    case "4": SearchMenu(); break;
                }
            }
        }

        static void VacancyResumeMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Управління вакансіями та резюме ---");
                Console.WriteLine("1. Додати вакансію\t5. Додати резюме");
                Console.WriteLine("2. Видалити вакансію\t6. Видалити резюме");
                Console.WriteLine("3. Змінити вакансію\t7. Змінити резюме");
                Console.WriteLine("4. Список вакансій\t8. Список резюме (сорт)");
                Console.WriteLine("9. Переглянути конкретну вакансію");
                Console.WriteLine("10. Переглянути конкретне резюме");
                Console.WriteLine("0. Назад");
                Console.Write("\nВибір: ");

                string s = Console.ReadLine();
                if (s == "0") break;

                try
                {
                    if (s == "1") {
                        var v = new Vacancy();
                        Console.Write("ID: "); v.Id = int.Parse(Console.ReadLine());
                        Console.Write("Назва: "); v.Title = Console.ReadLine();
                        Console.Write("Категорія: "); v.Category = Console.ReadLine();
                        Console.Write("Зарплата: "); v.Salary = decimal.Parse(Console.ReadLine());
                        manager.AddVacancy(v);
                        Console.WriteLine("Вакансію додано!");
                    }
                    else if (s == "2") {
                        Console.Write("Введіть ID вакансії для видалення: ");
                        int id = int.Parse(Console.ReadLine());
                        if (manager.RemoveVacancy(id)) Console.WriteLine("Видалено.");
                        else Console.WriteLine("ID не знайдено.");
                    }
                    else if (s == "3") {
                        Console.Write("Введіть ID вакансії для зміни: ");
                        int id = int.Parse(Console.ReadLine());
                        var v = manager.GetVacancy(id);
                        if (v != null) {
                            Console.Write("Нова назва: "); v.Title = Console.ReadLine();
                            Console.Write("Нова категорія: "); v.Category = Console.ReadLine();
                            Console.Write("Нова зарплата: "); v.Salary = decimal.Parse(Console.ReadLine());
                            Console.WriteLine("Дані оновлено.");
                        } else Console.WriteLine("Не знайдено.");
                    }
                    else if (s == "4") {
                        manager.Vacancies.OrderBy(v => v.Title).ToList().ForEach(Console.WriteLine);
                    }
                    else if (s == "5") {
                        var r = new Resume();
                        Console.Write("ID: "); r.Id = int.Parse(Console.ReadLine());
                        Console.Write("Посада (назва резюме): "); r.Title = Console.ReadLine();
                        Console.Write("Категорія: "); r.Category = Console.ReadLine();
                        Console.Write("Навички: "); r.Skills = Console.ReadLine();
                        manager.AddResume(r);
                        Console.WriteLine("Резюме додано!");
                    }
                    else if (s == "6") {
                        Console.Write("Введіть ID резюме для видалення: ");
                        int id = int.Parse(Console.ReadLine());
                        if (manager.RemoveResume(id)) Console.WriteLine("Видалено.");
                        else Console.WriteLine("ID не знайдено.");
                    }
                    else if (s == "7") {
                        Console.Write("Введіть ID резюме для зміни: ");
                        int id = int.Parse(Console.ReadLine());
                        var r = manager.GetResume(id);
                        if (r != null) {
                            Console.Write("Нова назва: "); r.Title = Console.ReadLine();
                            Console.Write("Нові навички: "); r.Skills = Console.ReadLine();
                            Console.WriteLine("Дані оновлено.");
                        } else Console.WriteLine("Не знайдено.");
                    }
                    else if (s == "8") {
                        manager.Resumes.OrderBy(r => r.Title).ToList().ForEach(Console.WriteLine);
                    }
                    else if (s == "9") {
                        Console.Write("ID вакансії: ");
                        int id = int.Parse(Console.ReadLine());
                        var v = manager.GetVacancy(id);
                        Console.WriteLine(v != null ? v.ToString() : "Не знайдено");
                    }
                    else if (s == "10") {
                        Console.Write("ID резюме: ");
                        int id = int.Parse(Console.ReadLine());
                        var r = manager.GetResume(id);
                        Console.WriteLine(r != null ? r.ToString() : "Не знайдено");
                    }
                }
                catch (VacancyException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[Помилка бізнес-логіки]: {ex.Message}");
                    Console.ResetColor();
                }
                catch (Exception)
                {
                    Console.WriteLine("\nПомилка введення даних (невірний формат).");
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
            }
        }

        static void UnemployedMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Управління безробітними ---");
                Console.WriteLine("1. Додати безробітного");
                Console.WriteLine("2. Видалити за ID");
                Console.WriteLine("3. Змінити дані");
                Console.WriteLine("4. Переглянути дані конкретного");
                Console.WriteLine("5. Список (сорт. за Прізвищем)");
                Console.WriteLine("6. Список (сорт. за Іменем)");
                Console.WriteLine("0. Назад");
                Console.Write("\nВибір: ");

                string s = Console.ReadLine();
                if (s == "0") break;

                try
                {
                    if (s == "1") {
                        var p = new Unemployed();
                        Console.Write("ID: "); p.Id = int.Parse(Console.ReadLine());
                        Console.Write("Прізвище: "); p.LastName = Console.ReadLine();
                        Console.Write("Ім'я: "); p.FirstName = Console.ReadLine();
                        Console.Write("Спеціалізація: "); p.Specialization = Console.ReadLine();
                        manager.AddUnemployed(p);
                        Console.WriteLine("Безробітного додано!");
                    }
                    else if (s == "2") {
                        Console.Write("ID для видалення: ");
                        int id = int.Parse(Console.ReadLine());
                        if (manager.RemoveUnemployed(id)) Console.WriteLine("Видалено.");
                        else Console.WriteLine("Не знайдено.");
                    }
                    else if (s == "3") {
                        Console.Write("ID для зміни: ");
                        int id = int.Parse(Console.ReadLine());
                        var p = manager.GetPerson(id);
                        if (p != null) {
                            Console.Write("Нове прізвище: "); p.LastName = Console.ReadLine();
                            Console.Write("Нове ім'я: "); p.FirstName = Console.ReadLine();
                            Console.WriteLine("Оновлено.");
                        } else Console.WriteLine("Не знайдено.");
                    }
                    else if (s == "4") {
                        Console.Write("ID для перегляду: ");
                        int id = int.Parse(Console.ReadLine());
                        var p = manager.GetPerson(id);
                        Console.WriteLine(p != null ? p.ToString() : "Не знайдено");
                    }
                    else if (s == "5") {
                        manager.People.OrderBy(x => x.LastName).ToList().ForEach(Console.WriteLine);
                    }
                    else if (s == "6") {
                        manager.People.OrderBy(x => x.FirstName).ToList().ForEach(Console.WriteLine);
                    }
                }
                catch (VacancyException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[Помилка бізнес-логіки]: {ex.Message}");
                    Console.ResetColor();
                }
                catch (Exception)
                {
                    Console.WriteLine("\nПомилка введення даних (невірний формат).");
                }

                Console.WriteLine("\nНатисніть клавішу...");
                Console.ReadKey();
            }
        }

        static void CompanyMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Управління замовниками ---");
                Console.WriteLine("1. Додати замовника");
                Console.WriteLine("2. Видалити замовника");
                Console.WriteLine("3. Змінити дані замовника");
                Console.WriteLine("4. Переглянути конкретного замовника");
                Console.WriteLine("5. Список (сорт. за Іменем контакту)");
                Console.WriteLine("6. Список (сорт. за Прізвищем контакту)");
                Console.WriteLine("0. Назад");
                Console.Write("\nВибір: ");

                string s = Console.ReadLine();
                if (s == "0") break;

                try
                {
                    if (s == "1") {
                        var c = new Company();
                        Console.Write("ID: "); c.Id = int.Parse(Console.ReadLine());
                        Console.Write("Назва компанії: "); c.CompanyName = Console.ReadLine();
                        Console.Write("Ім'я контакту: "); c.FirstName = Console.ReadLine();
                        Console.Write("Прізвище контакту: "); c.LastName = Console.ReadLine();
                        manager.AddCompany(c);
                        Console.WriteLine("Замовника додано!");
                    }
                    else if (s == "2") {
                        Console.Write("ID для видалення: ");
                        int id = int.Parse(Console.ReadLine());
                        if (manager.RemoveCompany(id)) Console.WriteLine("Видалено.");
                        else Console.WriteLine("Не знайдено.");
                    }
                    else if (s == "3") {
                        Console.Write("ID для зміни: ");
                        int id = int.Parse(Console.ReadLine());
                        var c = manager.GetCompany(id);
                        if (c != null) {
                            Console.Write("Нова назва компанії: "); c.CompanyName = Console.ReadLine();
                            Console.Write("Нове ім'я контакту: "); c.FirstName = Console.ReadLine();
                            Console.Write("Нове прізвище контакту: "); c.LastName = Console.ReadLine();
                            Console.WriteLine("Оновлено.");
                        } else Console.WriteLine("Не знайдено.");
                    }
                    else if (s == "4") {
                        Console.Write("ID для перегляду: ");
                        int id = int.Parse(Console.ReadLine());
                        var c = manager.GetCompany(id);
                        Console.WriteLine(c != null ? c.ToString() : "Не знайдено");
                    }
                    else if (s == "5") {
                        manager.Companies.OrderBy(x => x.FirstName).ToList().ForEach(Console.WriteLine);
                    }
                    else if (s == "6") {
                        manager.Companies.OrderBy(x => x.LastName).ToList().ForEach(Console.WriteLine);
                    }
                }
                catch (VacancyException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[Помилка бізнес-логіки]: {ex.Message}");
                    Console.ResetColor();
                }
                catch (Exception)
                {
                    Console.WriteLine("\nПомилка введення даних (невірний формат).");
                }

                Console.WriteLine("\nНатисніть клавішу...");
                Console.ReadKey();
            }
        }

        static void SearchMenu()
        {
            Console.Clear();
            Console.WriteLine("1. Пошук вакансій\n2. Пошук безробітних");
            string s = Console.ReadLine();
            Console.Write("Ключове слово: ");
            string key = Console.ReadLine();

            if (s == "1") {
                manager.Vacancies.Where(v => v.Title.Contains(key, StringComparison.OrdinalIgnoreCase)).ToList().ForEach(Console.WriteLine);
            } else {
                manager.People.Where(p => p.LastName.Contains(key, StringComparison.OrdinalIgnoreCase)).ToList().ForEach(Console.WriteLine);
            }
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}
