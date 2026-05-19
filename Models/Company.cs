namespace EmploymentCenter.Domain
{
    public class Company
    {
        public int Id { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public override string ToString() => $"ID:{Id} | Компанія: {CompanyName} (Контакт: {LastName} {FirstName})";
    }
}