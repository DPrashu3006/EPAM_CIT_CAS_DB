using CIT_Authorization.Domain.Common;
using CIT_Authorization.Domain.Entities;

namespace EPAM_CIT_CAS_DB.Domain.Entities
{
    public class Trainee : BaseEntity
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; }
        public int PracticeGroupId { get; set; }
        public PracticeGroup PracticeGroup { get; set; }
    }
}
