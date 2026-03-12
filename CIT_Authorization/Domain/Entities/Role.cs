using CIT_Authorization.Domain.Common;

namespace CIT_Authorization.Domain.Entities
{
    public class Role : BaseEntity
    {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public ICollection<UserRole> UserRoles { get; set; }
    }
}
