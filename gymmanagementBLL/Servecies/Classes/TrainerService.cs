using AutoMapper.Execution;
using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;

namespace gymmanagementBLL.Servecies.Classes
{
    public class TrainerService : ItrainerService
    {
        private readonly IunitOfWork unitOfWork;

        public TrainerService(IunitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

     

        public IEnumerable<TrainerViewModel> GetAllTrainer()
        {
            var trainer = unitOfWork.GetRepository<Trainer>().GetAll();

            if (trainer is null || !trainer.Any())
                return [];

            var trainerViewModel = trainer.Select(x => new TrainerViewModel
            {
                Id = x.Id,

                Name = x.Name,
                Phone = x.Phone,
                Specialties=x.Specialties.ToString(),
                Email=x.Email,
              
                


            });
           
           return trainerViewModel;
        }

        public TrainerViewModel trainerDetails(int trainerId)
        {
            var trainer = unitOfWork.GetRepository<Trainer>().GetById(trainerId);

            if (trainer is null)
                return null!;
            var TrainerViewModel = new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Phone = trainer.Phone,
                DateOfBirth=trainer.DateOfBirth.ToShortDateString(),
                Email = trainer.Email,
                Specialties = trainer.Specialties.ToString(),
                Address = FormatAdress(trainer.Address),
            };
            return TrainerViewModel;
        }
        public TrainerUpdateViewModel GetTrainerUpdate(int trainerId)
        {
            {
                var trainer = unitOfWork.GetRepository<Trainer>().GetById(trainerId);

                if (trainer is null)
                    return null;
                var trainerUpdate = new TrainerUpdateViewModel
                {
                    Name = trainer.Name,
                    Email = trainer.Email,
                    Phone = trainer.Phone,
                    Specialities = trainer.Specialties,
                    buildNumber = trainer.Address.buildNumber,
                    street = trainer.Address.street,
                    city = trainer.Address.city,

                };
                return trainerUpdate;
            }
            }


        public bool creatTrainer(CreatTrainerViewModel trainerModel)
        {

            try
            {
                if (isEmailExist(trainerModel.Email))
                    return false;

                if (isPhoneExist(trainerModel.Phone))
                    return false;



                var trainer = new Trainer
                {
                    Phone = trainerModel.Phone,
                    Email = trainerModel.Email,
                    Name = trainerModel.Name,
                    gender = trainerModel.Gender,
                    DateOfBirth = trainerModel.DateOFBirth,
                    Specialties = trainerModel.Specialities,
                    Address = new address
                    {
                        buildNumber =trainerModel.buildNumber,
                        city= trainerModel.city,
                        street= trainerModel.street,
                    }
                    
                };
unitOfWork.GetRepository<Trainer>().Add(trainer);
                unitOfWork.saveChanges();

                return true;

            }
            catch 
            {
                return false;
            }
        }
        public bool UpdateTrainer(TrainerUpdateViewModel updateModel, int TrainerId)
        {
            try
            {
                var trainer = unitOfWork.GetRepository<Trainer>().GetById(TrainerId);

                if (trainer is null)
                    return false;

                var isEmailExist = unitOfWork.GetRepository<Trainer>()
                     .GetAll(x => x.Email == trainer.Email && x.Id != TrainerId);

                var isPhoneExist = unitOfWork.GetRepository<Trainer>()
                     .GetAll(x => x.Phone == trainer.Phone && x.Id != TrainerId);

                if (isEmailExist.Any() || isPhoneExist.Any())
                    return false;

                trainer.Email = updateModel.Email;
                trainer.Phone = updateModel.Phone;
                trainer.updatedAt = DateTime.Now;
                trainer.Address.buildNumber = updateModel.buildNumber;
                trainer.Address.street = updateModel.street;
                trainer.Address.city = updateModel.city;

                trainer.Specialties = updateModel.Specialities;

                unitOfWork.GetRepository<Trainer>().Update(trainer);
                                    unitOfWork.saveChanges();

                return true;
            }
            catch { return false; }
        }



        public bool removeTrainer(int TrainerId)
        {
            var trainer = unitOfWork.GetRepository<Trainer>().GetById(TrainerId);

            if (trainer is null)
                return false;

            var active = unitOfWork.GetRepository<Booking>()
                     .GetAll(x => x.Id == trainer.Id && x.Session.startDate > DateTime.Now);
            if (active.Any())
           return false;

            unitOfWork.GetRepository<Trainer>().Delete(trainer);
            unitOfWork.saveChanges();

            return true;

        }



















        #region Helper
        private string FormatAdress(address address)
        {
            if (address == null)
                return "n/a";
            return $"{address.buildNumber} , {address.city} , {address.street}";
        }


        private bool isEmailExist(string email)
        {
            var existingTrainer = unitOfWork.GetRepository<Trainer>().GetAll(x => x.Email == email);
            return existingTrainer != null && existingTrainer.Any();

        }
        private bool isPhoneExist(string phone)
        {
            var existingTrainer = unitOfWork.GetRepository<Trainer>().GetAll(x => x.Phone == phone);
            return existingTrainer != null && existingTrainer.Any();

        }

      





        #endregion



    }


}
