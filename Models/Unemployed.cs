namespace EmploymentCenter.Models
{
    public class Unemployed
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialization { get; set; }

        public override string ToString() => $"ID:{Id} | {LastName} {FirstName} - {Specialization}";
    }
}
