using gym.dal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Repositoer.Interface
{
    public interface Igenericrepositer<Tentity> where Tentity : BaseEntity, new()
    {
        Task<Tentity?> GetByIdAsync(int id,CancellationToken ct=default);
        Task<IEnumerable<Tentity>> GetAllAsync(bool tracking=false, CancellationToken ct=default);
        void Add(Tentity entity);
        void Update(Tentity entity);
        void Delete(Tentity entity);
        Task<bool>AnyAsync(Expression<Func<Tentity, bool>> expression, CancellationToken ct = default);
        Task<Tentity?>firstordefaultAsync(Expression<Func<Tentity, bool>> expression, CancellationToken ct = default,bool tracking=false);
    }
}
