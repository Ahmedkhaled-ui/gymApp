using gymManamentDAL.Entites;
using gymManamentDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagementBLL.VeiwModels.TrainerViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }

        public string Specialties { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string DateOfBirth { get; set; } = null!;
        public string gender { get; set; } = null!;

    }
}
