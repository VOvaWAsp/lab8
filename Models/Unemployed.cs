namespace EmploymentCenter.Domain
{
    public class Unemployed : Person
    {
        public string Specialization { get; set; } = string.Empty;

        public override string ToString() => $"ID:{Id} | {LastName} {FirstName} - {Specialization}";
    }
}
