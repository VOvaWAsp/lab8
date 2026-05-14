namespace EmploymentCenter.Models
{
    public class Resume
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public string Skills { get; set; }
        public int UnemployedId { get; set; }

        public override string ToString() => $"[ID:{Id}] Резюме: {Title} (Категорія: {Category})";
    }
}
