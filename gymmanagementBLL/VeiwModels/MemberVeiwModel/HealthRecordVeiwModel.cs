using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagementBLL.VeiwModels.MemberVeiwModel
{
    public class HealthRecordVeiwModel
    {
        public int Height { get; set; }
        public int Width { get; set; }
        public string BloodType { get; set; } = null!;
        public string? note { get; set; }

    }
}
