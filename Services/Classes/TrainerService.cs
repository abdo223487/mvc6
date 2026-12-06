using AutoMapper;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Trainers;

namespace GymManagement.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, tracking: false, ct);

            if (trainer is null) return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }
    }
}
