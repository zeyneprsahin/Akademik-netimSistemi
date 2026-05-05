using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YönetimSistemi.Domain.Common;

namespace YönetimSistemi.Domain.Entities
{
    public class Grade : BaseEntity
    {
        public int EnrollmentId { get; set; }
        public Enrollment? Enrollment { get; set; }

        public double Midterm { get; set; }
        public double Final { get; set; }
        public double Average { get; set; }
        public string LetterGrade { get; set; } = string.Empty;
    }
}