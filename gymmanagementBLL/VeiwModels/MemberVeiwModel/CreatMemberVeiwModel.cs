using gymManamentDAL.Entites;
using gymManamentDAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagementBLL.VeiwModels.MemberVeiwModel
{
    public class CreatMemberVeiwModel
    {
        [Required(ErrorMessage = "Name is Required")]
        [RegularExpression(@"^[A-Za-z\s]+$" , ErrorMessage ="Name Must Contain latters and single")]
        public string Name { get; set; } = null!;

        [Required (ErrorMessage ="Email is Required")]
        [EmailAddress(ErrorMessage ="Invaild Email Adress")]
        [ DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;


        [Required(ErrorMessage = "Email is Required")]

        public Gender Gender { get; set; }


        [Required(ErrorMessage = "phone is Required")]
        [EmailAddress(ErrorMessage = "Invaild Phone Number")]
        [RegularExpression(@"^(010|011|012|015)\d{8}", ErrorMessage = "Phone Must Be Valid Egyption Number")]

        [DataType(DataType.PhoneNumber)]

        public string Phone { get; set; } = null!;


        [Required(ErrorMessage = "city is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "city must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "city Must Contain latters and spaces")]

        public string city { get; set; } = null!;


        [StringLength(150, MinimumLength = 2, ErrorMessage = "city must be between 2 and 150 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "street Must Contain latters and spaces")]

        [Required(ErrorMessage = "street is Required")]
        public string street { get; set; } = null!;


        [Required(ErrorMessage = "Buildibg Number is Required")]
        [Range(1 , int.MaxValue , ErrorMessage = "Building Number must be greater than 0 ") ]

        public int buildNumber { get; set; }

        [Required(ErrorMessage = "Date OF Birth is Required")]
        [DataType (DataType.Date)]
        public DateOnly DateOFBirth { get; set; } 


        [Required(ErrorMessage = "Health Record is  Required")]

        public HealthRecordVeiwModel HealthRecordVeiwModel { get; set; } = null!;


    }
}
