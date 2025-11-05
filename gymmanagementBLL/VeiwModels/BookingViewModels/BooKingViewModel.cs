namespace gymmanagementBLL.VeiwModels
{
    public class BooKingViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; } = null!;
        public int SessionId { get; set; }
        public string SessionName { get; set; } = null!;
        public string IsIsAttended { get; set; } = null!;
        public DateTime StarDate { get; set; }
        public DateTime SessionEnddate { get; set; }

        public DateTime SessionStarDate { get; set; }
        public string status
        {
            get
            {
                {
                    if (SessionStarDate > DateTime.Now)
                    {
                        return "Upcoming";

                    }
                    else if (SessionStarDate <= DateTime.Now && SessionEnddate >= DateTime.Now)
                    {
                        return "Ongoing";

                    }
                    else
                    {
                        return "Completed";
                    }


                }
                ;
            }





        }
    }
}
