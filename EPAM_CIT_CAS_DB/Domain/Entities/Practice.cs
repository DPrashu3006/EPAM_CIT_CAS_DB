using CIT_Authorization.Domain.Common;

namespace EPAM_CIT_CAS_DB.Domain.Entities
{
    public class Practice : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<SME> SMEs { get; set; }
        public PracticeOwner PracticeOwner { get; set; }
        public ICollection<PracticeGroup> PracticeGroups { get; set; }
    }
}
