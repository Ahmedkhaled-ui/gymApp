namespace gymmanagementBLL.VeiwModels
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string DurationDays { get; set; } = null!;
        public string Price { get; set; } = null!;
        public bool IsActive { get; set; }
        public bool MemberShipActive { get; set; }




    }
}
