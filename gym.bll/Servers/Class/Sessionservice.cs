using AutoMapper;
using gym.bll.Comment;
using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using gym.dal.Models;
using gym.dal.Repositoer.classs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Servers.Class
{
    public class Sessionservice : Isessionservice
    {
        private readonly Unitofwork unitofwork;
        private readonly IMapper mapper;

        public Sessionservice(Unitofwork unitofwork, IMapper mapper)
        {
            this.unitofwork = unitofwork;
            this.mapper = mapper;
        }

        public async Task<Ruselt> Createsessionaysan(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate) return Ruselt.vailtion("End date must be after start date.");

            if (model.StartDate <= DateTime.Now) return Ruselt.vailtion("Start date must be in the future.");
            if (model.Capacity < 1 || model.Capacity > 25) return Ruselt.vailtion(".");
            ;
            var train = await unitofwork.getrepositer<Trianer>().GetByIdAsync(model.TrainerId);
            if (train == null) return Ruselt.notfound("Trainer not found.");
            var catogery = await unitofwork.getrepositer<Category>().GetByIdAsync(model.CategoryId);
            if (catogery == null) return Ruselt.notfound("Category not found.");
            var isvaild = Enum.TryParse<Specialty>(catogery.categoryname, out var specialty);
            if (!isvaild || train.specialty != specialty) return Ruselt.vailtion("Cannot create this session for this trainer.");
            var session = mapper.Map<Session>(model);
            unitofwork.getrepositer<Session>().Add(session);
            var result = await unitofwork.savechangeasyn(ct);
            return result > 0 ? Ruselt.ok() : Ruselt.fil("Failed to create session.");

        }

        public async Task<IEnumerable<CategorySelectViewModel>> Getcategoryaysan(CancellationToken ct = default)
        {
            var result = await unitofwork.getrepositer<Category>().GetAllAsync(ct: ct);
            return mapper.Map<IEnumerable<CategorySelectViewModel>>(result);
        }

        public async Task<Ruselt<SessionViewModel?>> getsessionbyidasyan(int sessionid, CancellationToken ct = default)
        {
            var sessiono = await unitofwork.sessionrepositer.GetAllsessionandtrianandcatoger(sessionid, ct);
            if (sessiono == null)
                return Ruselt<SessionViewModel?>.notfound("session not found");
            else
            {
                // If sessiono is IEnumerable<Session>, get the first or default
                var sessionEntity = sessiono.FirstOrDefault();
                if (sessionEntity == null)
                    return Ruselt<SessionViewModel?>.notfound("session not found");

                var mapsession = mapper.Map<Session, SessionViewModel>(sessionEntity);
                mapsession.AvailableSlots = mapsession.Capacity - await unitofwork.sessionrepositer.getcountofbookingslotes(sessionid, ct);
                return Ruselt<SessionViewModel?>.ok(mapsession);
            }
        }

        public async Task<IEnumerable<SessionViewModel>> GetSessionsaysan(CancellationToken ct = default)
        {
            var session = await unitofwork.sessionrepositer.GetAllAsync();
            if (session == null || !session.Any()) return null;
            var mapsession = session.Select(s => new SessionViewModel()
            {
                Id = s.id,
                Capacity = s.capacity,
                CategoryName = s.Category.categoryname,
                TrainerName = s.Traner.Name,
                StartDate = s.starttime,
                EndDate = s.endtime,
                Description = s.description,
            });
            foreach (var sessionView in mapsession)
            {
                sessionView.AvailableSlots = sessionView.Capacity - await unitofwork.sessionrepositer.getcountofbookingslotes(sessionView.Id, ct);

            }
            return mapsession;


        }

        public async Task<IEnumerable<TrainerSelectViewModel>> Gettrainersaysan(CancellationToken ct = default)
        {
            var result = await unitofwork.getrepositer<Trianer>().GetAllAsync(ct: ct);
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(result);
        }

        public async Task<Ruselt<UpdateSessionViewModel>> Getupdatesessionbyidasyan(int sessionid, CancellationToken ct)
        {
            var session = await unitofwork.sessionrepositer.GetByIdAsync(sessionid);
            if (session == null) return Ruselt<UpdateSessionViewModel>.notfound("session not found");
            if (session.starttime <= DateTime.Now)
                return Ruselt<UpdateSessionViewModel>.fil("");
            var booking = await unitofwork.sessionrepositer.getcountofbookingslotes(sessionid);
            if (booking > 0)
                return Ruselt<UpdateSessionViewModel>.fil("");
            var mapsession = mapper.Map<UpdateSessionViewModel>(session);
            return Ruselt<UpdateSessionViewModel>.ok(mapsession);
        }

        public async Task<Ruselt> REmovesession(int sessionid, CancellationToken ct = default)
        {
           var session=await unitofwork.sessionrepositer.GetByIdAsync(sessionid, ct);
            if (session == null) return Ruselt.notfound("session not found");
            if (session.endtime >= DateTime.Now) return Ruselt.fil("");
            var booking=await unitofwork.sessionrepositer.getcountofbookingslotes(sessionid);
            if (booking > 0) return Ruselt.fil("");
            unitofwork.sessionrepositer.Delete(session);
            var ruselt = await unitofwork.savechangeasyn(ct);
            return ruselt > 0 ? Ruselt.ok() : Ruselt.fil("");

        }

        public async Task<Ruselt> Updatesessionasyan(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await unitofwork.sessionrepositer.GetByIdAsync(id);
            if (session == null) return Ruselt.notfound("session not found");
            if (session.starttime <= DateTime.Now)
                return Ruselt.fil("");
            if (session.starttime <= model.EndDate) return Ruselt.vailtion("");
            var booking = await unitofwork.sessionrepositer.getcountofbookingslotes(id);
            if (booking > 0)
                return Ruselt.fil("");
            if (model.StartDate <= DateTime.Now) return Ruselt.vailtion("");
            var train = await unitofwork.getrepositer<Trianer>().GetByIdAsync(model.TrainerId);
            if (train == null) return Ruselt.notfound("Trainer not found.");
            var catogery = await unitofwork.getrepositer<Category>().GetByIdAsync(session.categoryId);
            if (catogery == null) return Ruselt.notfound("Category not found.");
            var isvaild = Enum.TryParse<Specialty>(catogery.categoryname, out var specialty);
            if (!isvaild || train.specialty != specialty) return Ruselt.vailtion("Cannot create this session for this trainer.");
            mapper.Map(model,session);
            session.UpdatedAt = DateTime.Now;
            unitofwork.sessionrepositer.Add(session);
            var result = await unitofwork.savechangeasyn(ct);
            return result > 0 ? Ruselt.ok() : Ruselt.fil("");
        }
    }
}
