

namespace gymManamentDAL.Entites
{
    public abstract class BaseEntity
    {
        public  int Id { get; }
        public DateTime createdAt { get; set; }
        public DateTime? updatedAt { get; set; }

    }
}
