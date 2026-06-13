using gym.bll.Comment;
using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using gym.dal.Models;
using gym.dal.Repositoer.classs;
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
        private readonly Unitofwork unitofwork;

        public PLanservers(Unitofwork unitofwork)
        {

            this.unitofwork = unitofwork;
        }

        public async Task<IEnumerable<Planviewmodel>> GetAllplansAsync(CancellationToken ct = default)
        {
            var plans = await unitofwork.getrepositer<Plan>().GetAllAsync(ct: ct);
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
           var Plan=await unitofwork.getrepositer<Plan>().GetByIdAsync(planid, ct: ct);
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
          var plan=await unitofwork.getrepositer<Plan>().GetByIdAsync(planid,ct: ct);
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

        public async Task<bool> toactividplan(int planid, CancellationToken ct = default)=> await unitofwork.getrepositer<MeberShip>().AnyAsync(m=>m.PlanId == planid&&m.Enddate>DateTime.Now,ct);
   

        public async Task<Ruselt> updatplandetailsaynce(int id, Updateplanviewmember model, CancellationToken ct = default)
        {
            var plan = await unitofwork.getrepositer<Plan>().GetByIdAsync(id, ct);
            if(plan is null )return Ruselt.notfound("");
            if(await toactividplan(id,ct)) return Ruselt.notfound("");
            plan.Description = model.Description;
            plan.Price = model.price;
            plan.durationdays = model.durationdays;
            plan.UpdatedAt = DateTime.Now;
            unitofwork.getrepositer<Plan>().Update(plan);
            var ruslt = await unitofwork.savechangeasyn(ct);
            return ruslt > 0?Ruselt.ok():Ruselt.fil("");
        }
    }
}
