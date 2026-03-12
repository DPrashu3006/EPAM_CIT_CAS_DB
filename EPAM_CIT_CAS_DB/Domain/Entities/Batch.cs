using CIT_Authorization.Domain.Common;

namespace EPAM_CIT_CAS_DB.Domain.Entities
{
    public class Batch : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ICollection<PracticeGroup> PracticeGroups { get; set; }
    }
}
