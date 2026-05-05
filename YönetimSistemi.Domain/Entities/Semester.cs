using YönetimSistemi.Domain.Common;

namespace YönetimSistemi.Domain.Entities
{
    public class Semester : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int Year { get; set; }
    }
}
