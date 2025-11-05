namespace gymmanagementBLL.VeiwModels
{
    public class MemberVeiwModel
    {
        public int Id { get; set; } 
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Photo { get; set; } = null!;
        public string gendar { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Adress { get; set; } = null!;
        public string DateOfBirth { get; set; } = null!;

        public int PlanId { get; set; } 

        public string PlanName { get; set; } = null!;
        public string StartDate { get; set; } = null!;
        public string EndDate { get; set; } = null!;
        public string BookingDate { get; set; } = null!;



    }
}
