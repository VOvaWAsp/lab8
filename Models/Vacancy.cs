namespace EmploymentCenter.Domain
{
    public class Vacancy
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public override string ToString() => $"[Вакансія ID:{Id}] {Title} | Категорія: {Category} | ЗП: {Salary}";
    }
}
