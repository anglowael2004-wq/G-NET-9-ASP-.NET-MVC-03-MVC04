using gym.dal.Models;
using gym.dal.Repositoer.Interface;
using gym.Pl.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Repositoer.classs
{
    public class genericrepositer<Tentity> : Igenericrepositer<Tentity> where Tentity : BaseEntity, new()
    {
        private readonly Gymdpcontext _context;
        private readonly DbSet<Tentity> _set;
        public genericrepositer(Gymdpcontext context)
        {
            _context = context;
            _set = _context.Set<Tentity>();
        }
        public async Task<int> AddAsync(Tentity entity)
        {
           await _set.AddAsync(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<Tentity, bool>> expression, CancellationToken ct = default)
        {
            return await _set.AsNoTracking().AnyAsync(expression, ct);
        }

        public async Task<int> DeleteAsync(Tentity entity)
        {
           _set.Remove(entity);
            return await _context.SaveChangesAsync();
        }

        public Task<Tentity?> firstordefaultAsync(Expression<Func<Tentity, bool>> expression, CancellationToken ct = default, bool tracking = false)
        {
           IQueryable<Tentity> query = tracking ? _set : _set.AsNoTracking();
           return query.FirstOrDefaultAsync(expression);
        }

        public async Task<IEnumerable<Tentity>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Tentity> query = tracking ? _set : _set.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<Tentity?> GetByIdAsync(int id, CancellationToken ct = default)=>await _set.FindAsync(id , ct);
        
        

        public Task<int> UpdateAsync(Tentity entity)
        {
            _set.Update(entity);
            return _context.SaveChangesAsync();
        }
    }
}
