using System;
using System.Collections.Generic;
using System.Linq;
using EmploymentCenter.Models;

namespace EmploymentCenter
{
    public class EmploymentManager
    {
        public List<Vacancy> Vacancies = new List<Vacancy>();
        public List<Resume> Resumes = new List<Resume>();
        public List<Unemployed> People = new List<Unemployed>();
        public List<Company> Companies = new List<Company>();

        public bool RemoveVacancy(int id) => Vacancies.RemoveAll(v => v.Id == id) > 0;
        public bool RemoveResume(int id) => Resumes.RemoveAll(r => r.Id == id) > 0;
        public bool RemoveUnemployed(int id) => People.RemoveAll(p => p.Id == id) > 0;
        public bool RemoveCompany(int id) => Companies.RemoveAll(c => c.Id == id) > 0;

        public Vacancy GetVacancy(int id) => Vacancies.FirstOrDefault(v => v.Id == id);
        public Resume GetResume(int id) => Resumes.FirstOrDefault(r => r.Id == id);
        public Unemployed GetPerson(int id) => People.FirstOrDefault(p => p.Id == id);
        public Company GetCompany(int id) => Companies.FirstOrDefault(c => c.Id == id);

        public void AddUnemployed(Unemployed p)
        {
            People.Add(p);
        }

        public void AddCompany(Company c)
        {
            Companies.Add(c);
        }
    }
}
