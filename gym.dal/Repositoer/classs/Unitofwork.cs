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
    public class Unitofwork : IUnitofwork
    {
        private readonly Gymdpcontext _dbContext;
        private readonly Dictionary<string, object> _repositre = [];
        public Unitofwork(Gymdpcontext dbContext, Isessionrepositer sessionrepositer)
        {
            _dbContext = dbContext;
            this.sessionrepositer = sessionrepositer;
        }

        public Isessionrepositer sessionrepositer {  get;  }

        public Igenericrepositer<Tentity> getrepositer<Tentity>() where Tentity : BaseEntity, new()
        {
            var typename= typeof(Tentity).Name;
            if( _repositre.TryGetValue(typename,out object? value))
                return (Igenericrepositer<Tentity>)value;
            else
            {
                var rep = new genericrepositer<Tentity>(_dbContext);
                _repositre[typename] = rep;
                return rep;
            }
            
        }

        public async Task<int> savechangeasyn(CancellationToken ct = default)=>await _dbContext.SaveChangesAsync(ct);
        
    }
}
