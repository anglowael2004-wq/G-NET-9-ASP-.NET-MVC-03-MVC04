using gym.bll.Comment;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Servers.Interface
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default);
        Task<Ruselt> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        Task<Ruselt> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default);
        Task<Ruselt> RemoveTrainerAsync(int trainerId, CancellationToken ct = default);
    }
}
