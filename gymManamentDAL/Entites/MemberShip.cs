using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymManamentDAL.Entites
{
    public class MemberShip : BaseEntity

    {
        public DateTime EndDate { get; set; }
        public string stutes { get
            {

                if (DateTime.Now > EndDate)
                
                    return "Expired";
               
                else
                
                    return "Active";
                
            }
        }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int PlanId { get; set; }
        public Plans Plan { get; set; } = null!;

    }
}
