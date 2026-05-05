using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YönetimSistemi.Domain.Common;

namespace YönetimSistemi.Domain.Entities
{
    public class Classroom : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }

        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new List<CourseSchedule>();
    }
}