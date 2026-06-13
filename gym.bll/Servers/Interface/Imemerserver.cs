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
    public interface Imemerserver
    {
        Task<IEnumerable<MemberVIew>> GetAllMembersAsync(CancellationToken ct=default); 
        Task<Ruselt> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct=default);
        Task<MemberVIew?> getmemberdetailsbyidaync(int Memberid, CancellationToken ct = default);
        Task<HealthRecordViewModel?> GetHealthRecordAsync(int memberId, CancellationToken ct = default);
        Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
        Task<Ruselt> updatememberdetailsaynce(int id, MemberToUpdateViewModel model, CancellationToken ct = default);
        Task<Ruselt> deletemember(int memberid , CancellationToken ct = default);
    }
}
