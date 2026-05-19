namespace EmploymentCenter.Domain
{
    public class Resume
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Skills { get; set; } = string.Empty;

        public int UnemployedId { get; set; }

        public override string ToString() => $"[ID:{Id}] Резюме: {Title} (Категорія: {Category})";
    }
}
