using gym.dal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Repositoer.Interface
{
    public interface Isessionrepositer:Igenericrepositer<Session>
    {
        Task<IEnumerable<Session>> GetAllsessionandtrianandcatoger(int sessionid, CancellationToken ct=default);
        Task<int> getcountofbookingslotes(int sessionid, CancellationToken ct = default); 
        Task<Session>getsessionbyidwithcatogerandtrainer(int sessionid,CancellationToken ct=default);
    }
}
