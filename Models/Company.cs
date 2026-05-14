namespace EmploymentCenter.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPersonLastName { get; set; }
        public string ContactPersonFirstName { get; set; }

        public override string ToString() => $"ID:{Id} | Компанія: {Name} (Контакт: {ContactPersonLastName})";
    }
}
