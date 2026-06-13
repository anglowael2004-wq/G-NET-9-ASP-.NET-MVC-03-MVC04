using gym.dal.Models;
using gym.dal.Repositoer.Interface;
using gym.Pl.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Repositoer.classs
{
    public class Sessionrepositer : genericrepositer<Session>, Isessionrepositer
    {
        private readonly Gymdpcontext context;

        public Sessionrepositer(Gymdpcontext context) : base(context)
        {
            this.context = context;
        }

      public async  Task<IEnumerable<Session>> GetAllsessionandtrianandcatoger(int sessionid, CancellationToken ct = default)
        {
            var qure = context.Sessions.AsNoTracking().Include(c => c.Traner).Include(c => c.Category);
            return await qure.ToListAsync();
        }

      

        public async Task<int> getcountofbookingslotes(int sessionid, CancellationToken ct = default)
        {
        return await context.bookings.AsNoTracking().CountAsync(s => s.SessionId == sessionid);


        }

        public async Task<Session> getsessionbyidwithcatogerandtrainer(int sessionid, CancellationToken ct = default)
        {
            return await context.Sessions.AsNoTracking().Include(s => s.Traner).Include(s => s.Category).FirstOrDefaultAsync(s => s.id == sessionid);
        }
    }
}
    

