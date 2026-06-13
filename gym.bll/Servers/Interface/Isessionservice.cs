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
    public interface Isessionservice
    {
        Task<IEnumerable<SessionViewModel>> GetSessionsaysan(CancellationToken ct=default);
        Task<Ruselt> Createsessionaysan(CreateSessionViewModel model, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> Gettrainersaysan(CancellationToken ct = default);
        Task<IEnumerable<CategorySelectViewModel>> Getcategoryaysan(CancellationToken ct = default);
        Task<Ruselt<SessionViewModel?>> getsessionbyidasyan(int sessionid, CancellationToken ct = default);
        Task<Ruselt<UpdateSessionViewModel>> Getupdatesessionbyidasyan(int sessionid, CancellationToken ct);
        Task<Ruselt> Updatesessionasyan(int id,  UpdateSessionViewModel model ,CancellationToken ct = default);
        Task<Ruselt>REmovesession(int  sessionid, CancellationToken ct = default);

    }
}
