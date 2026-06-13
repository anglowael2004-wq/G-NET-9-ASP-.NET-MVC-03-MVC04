using gym.dal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Repositoer.Interface
{
    public interface IUnitofwork
    {
        Igenericrepositer<Tentity> getrepositer<Tentity>() where Tentity :BaseEntity,new();
        Task<int> savechangeasyn(CancellationToken ct = default);
        public Isessionrepositer sessionrepositer { get; }

    }
}
