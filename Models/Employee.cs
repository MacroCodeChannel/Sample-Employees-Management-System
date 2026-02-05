using System.ComponentModel;

namespace SampleEmployeesManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }


        [DisplayName("Middle Name")]
        public string MiddleName { get; set; }


        [DisplayName("Last Name")]
        public string LastName { get; set; }


        [DisplayName("Email Address")]
        public string EmailAddress { get; set; }


        [DisplayName("Address")]
        public string Address { get; set; }


        [DisplayName("Country Name")]
        public string Country { get; set; }


        [DisplayName("Gender")]
        public string Gender { get; set; }


        [DisplayName("Full Name")]
        public string FullName => $"{FirstName} {MiddleName} {LastName}";


        [DisplayName("Ethnicity")]
        public string  Ethnicity { get; set; }

    }
}
