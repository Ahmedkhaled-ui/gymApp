

namespace gymManamentDAL.Entites
{
    public class Member : gymUser
    {
        public string? Photo { get; set; }
        

        public HealthRecord HealthRecord { get; set; } = null!;
        public ICollection<MemberShip> MemberShips { get; set; } = null!;
        public ICollection<Booking> MemberSession { get; set; } = null!;
    }
}
