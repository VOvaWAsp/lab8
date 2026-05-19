using System.Collections.Generic;
using System.Linq;

namespace EmploymentCenter.Domain
{
    public class EmploymentManager
    {
        public List<Vacancy> Vacancies { get; } = new List<Vacancy>();

        public List<Resume> Resumes { get; } = new List<Resume>();

        public List<Unemployed> People { get; } = new List<Unemployed>();

        public List<Company> Companies { get; } = new List<Company>();

        public void AddVacancy(Vacancy v)
        {
            if (Vacancies.Any(x => x.Id == v.Id))
                throw new VacancyException($"Помилка: Вакансія з ID {v.Id} вже існує!");
            Vacancies.Add(v);
        }

        public void AddResume(Resume r)
        {
            if (Resumes.Any(x => x.Id == r.Id))
                throw new VacancyException($"Помилка: Резюме з ID {r.Id} вже існує!");
            Resumes.Add(r);
        }

        public void AddUnemployed(Unemployed p)
        {
            if (People.Any(x => x.Id == p.Id))
                throw new VacancyException($"Помилка: Безробітний з ID {p.Id} вже існує в системі!");
            People.Add(p);
        }

        public void AddCompany(Company c)
        {
            if (Companies.Any(x => x.Id == c.Id))
                throw new VacancyException($"Помилка: Компанія з ID {c.Id} вже існує в системі!");
            Companies.Add(c);
        }

        public bool RemoveVacancy(int id) => Vacancies.RemoveAll(v => v.Id == id) > 0;

        public bool RemoveResume(int id) => Resumes.RemoveAll(r => r.Id == id) > 0;

        public bool RemoveUnemployed(int id) => People.RemoveAll(p => p.Id == id) > 0;

        public bool RemoveCompany(int id) => Companies.RemoveAll(c => c.Id == id) > 0;

        public Vacancy? GetVacancy(int id) => Vacancies.FirstOrDefault(v => v.Id == id);

        public Resume? GetResume(int id) => Resumes.FirstOrDefault(r => r.Id == id);

        public Unemployed? GetPerson(int id) => People.FirstOrDefault(p => p.Id == id);

        public Company? GetCompany(int id) => Companies.FirstOrDefault(c => c.Id == id);
    }
}
