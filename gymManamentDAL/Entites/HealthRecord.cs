

using System.ComponentModel.DataAnnotations.Schema;

namespace gymManamentDAL.Entites
{
    [Table("Members")]

    public class HealthRecord : BaseEntity
    {
        public int Heigth { get; set; }
        public int Weight { get; set; }
        public string BloodType { get; set; } = null!;
        public string? Note { get; set; }
    }
}
