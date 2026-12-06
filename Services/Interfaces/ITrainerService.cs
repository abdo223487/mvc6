using GymManagement.ViewModels.Trainers;

namespace GymManagement.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default);
    }
}
