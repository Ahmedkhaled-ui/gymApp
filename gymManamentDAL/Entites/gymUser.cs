using gymManamentDAL.Enum;
using Microsoft.EntityFrameworkCore;


namespace gymManamentDAL.Entites
{
    [Owned]
    public class address
    {
        public string city { get; set; } = null!;
        public string street { get; set; } = null!;
        public int buildNumber { get; set; }
    }
    public abstract class gymUser : BaseEntity

    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public address Address { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender   gender { get; set; }


    }
}
