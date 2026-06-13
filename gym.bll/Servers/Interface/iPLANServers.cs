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
    public interface iPLANServers
    {
        Task<IEnumerable<Planviewmodel>> GetAllplansAsync(CancellationToken ct = default);
        Task<Planviewmodel?> getplandetailsbyidaync(int planid, CancellationToken ct = default);
        Task<Updateplanviewmember?> GetplanToUpdateAsync(int planid, CancellationToken ct = default);
        Task<Ruselt> updatplandetailsaynce(int id, Updateplanviewmember model, CancellationToken ct = default);
        Task< bool> toactividplan(int planid, CancellationToken ct = default);
    }
}
