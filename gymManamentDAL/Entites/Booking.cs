using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymManamentDAL.Entites
{
    public class Booking : BaseEntity
    {
        public bool IsAttended { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }

        public int SessionId { get; set; }
        public Sessions Session { get; set; }
    }
}
