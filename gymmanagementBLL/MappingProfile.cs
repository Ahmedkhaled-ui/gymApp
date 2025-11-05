using AutoMapper;
using gymmanagementBLL.VeiwModels;
using gymManamentDAL.Entites;

namespace gymmanagementBLL
{
    public class MappingProfile : Profile
    {

        public MappingProfile() {
            MappingSession();

        }





        #region Helper
        private void MappingSession()
        {
            CreateMap<Sessions, SessionViewModel>()
                     .ForMember(des => des.categoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                     .ForMember(des => des.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                     .ForMember(des => des.AvailableSlots, opt => opt.Ignore());


            CreateMap<creatSessionViewModel, Sessions>();
            CreateMap<UpdateSessionsVeiwModel, Sessions>().ReverseMap();

            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();

        }
        #endregion
    };




    } 
