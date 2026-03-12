using CIT_Authorization.Domain.Common;
using CIT_Authorization.Domain.Entities;

namespace EPAM_CIT_CAS_DB.Domain.Entities
{
    public class SME : BaseEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PracticeId { get; set; }
        public Practice Practice { get; set; }
        public ICollection<PracticeGroup> PracticeGroups { get; set; }
    }
}
