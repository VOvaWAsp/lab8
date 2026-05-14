namespace EmploymentCenter.Models
{
    public class Vacancy
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public override string ToString() => $"[Вакансия ID:{Id}] {Title} | Категорія: {Category} | ЗП: {Salary}";
    }
}
