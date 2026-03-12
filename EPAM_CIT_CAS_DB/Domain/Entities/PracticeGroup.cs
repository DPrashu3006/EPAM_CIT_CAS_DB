using CIT_Authorization.Domain.Common;

namespace EPAM_CIT_CAS_DB.Domain.Entities
{
    public class PracticeGroup : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BatchId { get; set; }
        public int PracticeId { get; set; }
        public int SMEId { get; set; }
        public Batch Batch { get; set; }
        public Practice Practice { get; set; }
        public SME SME { get; set; }
        public ICollection<Trainee> Trainees { get; set; }
    }
}
