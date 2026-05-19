using System;

namespace EmploymentCenter.Domain
{
    public class VacancyException : Exception
    {
        public VacancyException(string message) : base(message) { }
    }
}
