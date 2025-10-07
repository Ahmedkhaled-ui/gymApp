

namespace gymManamentDAL.Entites
{
    public class Sessions :BaseEntity
    {
        public string Description { get; set; }
        public int Capacity { get; set; }

        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public ICollection<Booking> Bookings { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public Trainer Trainer { get; set; }         
        public int TrainerId { get; set; }
    }
}
