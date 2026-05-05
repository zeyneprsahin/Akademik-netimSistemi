using YönetimSistemi.Domain.Common;

namespace YönetimSistemi.Domain.Entities
{
    public class CourseSchedule : BaseEntity
    {
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public int ClassroomId { get; set; }
        public Classroom? Classroom { get; set; }

        public string Day { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
    }
}