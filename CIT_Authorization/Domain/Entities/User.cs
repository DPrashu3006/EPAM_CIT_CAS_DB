using CIT_Authorization.Domain.Common;

namespace CIT_Authorization.Domain.Entities
{
    public class User : BaseEntity
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EmployeeId { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public string SSOUserId { get; set; }
        public ICollection<UserRole> UserRoles { get; set; }

        public User(string firstName,string middleName,string lastName,string employeeId,string email,string contact)
        {
            this.FirstName = firstName;
            this.MiddleName = middleName;
            this.LastName = lastName;
            this.EmployeeId = employeeId;
            this.Email = email;
            this.Contact = contact;
        }

        public User() { }
    }
}
