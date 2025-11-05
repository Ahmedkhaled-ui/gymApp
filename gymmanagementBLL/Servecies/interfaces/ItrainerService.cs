using gymmanagementBLL.VeiwModels;

namespace gymmanagementBLL.Servecies.interfaces
{
    public interface ItrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainer();

        bool creatTrainer(CreatTrainerViewModel trainerModel);
        bool UpdateTrainer(TrainerUpdateViewModel updateModel , int TrainerId);
        bool removeTrainer(int TrainerId);

        TrainerViewModel trainerDetails(int trainerId);
        TrainerUpdateViewModel GetTrainerUpdate(int trainerId);

    }
}
