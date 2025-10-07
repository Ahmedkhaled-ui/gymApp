

namespace gymManamentDAL.Entites
{
    public class Plans : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDay { get; set; }
        public decimal Price { get; set; }
        public bool Isactive { get; set; }
        public ICollection<MemberShip> MemberShips { get; set; } = null!;
    }
}
