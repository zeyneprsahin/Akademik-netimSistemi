using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YönetimSistemi.Domain.Common;

namespace YönetimSistemi.Domain.Entities
{
    public class Course : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Credit { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new List<CourseSchedule>();
    }
}