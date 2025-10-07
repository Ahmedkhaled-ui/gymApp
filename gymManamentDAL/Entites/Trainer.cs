using gymManamentDAL.Enum;


namespace gymManamentDAL.Entites
{
    public class Trainer: gymUser
    {
        public Specialities Specialties { get; set; }
        public ICollection<Sessions> Sessions { get; set; } = null!;
    }
}
