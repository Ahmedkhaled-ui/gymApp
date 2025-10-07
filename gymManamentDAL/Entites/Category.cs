

namespace gymManamentDAL.Entites
{
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; }= null!;
        public ICollection<Sessions> sessions { get; set; } = null!;
    }
}
