using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using gym.dal.Models;
using gym.dal.Repositoer.Interface;
using gym.Pl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Servers.Class
{
    public class PLanservers:iPLANServers
    {
        private readonly Igenericrepositer<Plan>  _planetcrepositer;
        private readonly Igenericrepositer<MeberShip> _membershiprepositer;
        public PLanservers(Igenericrepositer<Plan> planrepositer, Igenericrepositer<MeberShip> membershiprepositer) { 
        _membershiprepositer = membershiprepositer;
            _planetcrepositer = planrepositer;
        }

        public async Task<IEnumerable<Planviewmodel>> GetAllplansAsync(CancellationToken ct = default)
        {
            var plans = await _planetcrepositer.GetAllAsync(ct: ct);
             return plans.Select(m => new Planviewmodel
            {
                Id=m.id,
                 Name  = m.Name,
               durationdays = m.durationdays,
               Description=m.Description,
               isactived=m.IsActive,
               prices=m.Price
               
            });
        }

        public async Task<Planviewmodel?> getplandetailsbyidaync(int planid, CancellationToken ct = default)
        {
           var Plan=await _planetcrepositer.GetByIdAsync(planid, ct: ct);
            if (Plan == null) return null;
            else
                return new Planviewmodel
                {
                    Name = Plan.Name,
                    durationdays = Plan.durationdays,
                    Description = Plan.Description,
                    isactived = Plan.IsActive,
                    prices = Plan.Price

                };
        }

        public async Task<Updateplanviewmember?> GetplanToUpdateAsync(int planid, CancellationToken ct = default)
        {
          var plan=await _planetcrepositer.GetByIdAsync(planid,ct: ct);
            if (plan is null || ! plan.IsActive) return null;
            if (await toactividplan(planid, ct)) return null;
            else
                return  new Updateplanviewmember
                {
                    Name = plan.Name,
                    durationdays = plan.durationdays,
                    Description = plan.Description,
                    price=plan.Price
                   
                };

        }

        public async Task<bool> toactividplan(int planid, CancellationToken ct = default)=> await _membershiprepositer.AnyAsync(m=>m.PlanId == planid&&m.Enddate>DateTime.Now,ct);
   

        public async Task<bool> updatplandetailsaynce(int id, Updateplanviewmember model, CancellationToken ct = default)
        {
            var plan = await _planetcrepositer.GetByIdAsync(id, ct);
            if(plan is null )return false;
            if(await toactividplan(id,ct)) return false;
            plan.Description = model.Description;
            plan.Price = model.price;
            plan.durationdays = model.durationdays;
            plan.UpdatedAt = DateTime.Now;
            var ruslt= await _planetcrepositer.UpdateAsync(plan);
            return ruslt > 0;
        }
    }
}
