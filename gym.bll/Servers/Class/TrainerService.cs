using gym.bll.Comment;
using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using gym.dal.Models;
using gym.dal.Repositoer.classs;
using gym.dal.Repositoer.Interface;
using gym.Pl.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Servers.Class
{
    public class TrainerService:ITrainerService
    {
        private readonly Unitofwork unitofwork;

        public TrainerService(Unitofwork unitofwork)
        {

            this.unitofwork = unitofwork;
        }

        public async Task<Ruselt> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
           if(await unitofwork.getrepositer<Trianer>().AnyAsync(n=>n.Email==model.Email,ct)) return Ruselt.notfound("") ;
            if (await unitofwork.getrepositer<Trianer>().AnyAsync(n => n.Phone == model.Phone, ct)) return Ruselt.notfound("");
            var trainer = new Trianer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                specialty = model.Specialties,
                gender = model.Gender,
                dateofbirth = model.DateOfBirth,
                Address = new address
                {
                    City = model.City,
                    buildnumber = model.BuildingNumber,
                    Street = model.Street,
                }


            };
             unitofwork.getrepositer<Trianer>().Add(trainer);
            var result = await unitofwork.savechangeasyn(ct);
            return result>0?Ruselt.ok():Ruselt.fil("") ;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
           var trainer= await unitofwork.getrepositer<Trianer>().GetAllAsync(ct:ct);
            return trainer.Select(s => new TrainerViewModel
            {
                Id = s.id,
                Name = s.Name,
                Email = s.Email,
                Phone = s.Phone,
                Specialties = s.specialty.ToString(),
            });
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await unitofwork.getrepositer<Trianer>().GetByIdAsync(trainerId, ct);
            if (trainer == null) return null;
            else
                return new TrainerViewModel
                {
                    Name = trainer.Name,
                    Email = trainer.Email,
                    Phone = trainer.Phone,
                    Specialties = trainer.specialty.ToString(),
                    DateOfBirth = trainer.dateofbirth.ToString(),
                    Address = $"{trainer.Address.buildnumber}-{trainer.Address.City}-{trainer.Address.Street}"

                };
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
          var trian=await unitofwork.getrepositer<Trianer>().GetByIdAsync(trainerId,ct);
            if (trian == null) return null;
            else
                return new TrainerToUpdateViewModel
                {
                    Name = trian.Name,
                    Email = trian.Email,
                    Phone = trian.Phone,
                    BuildingNumber = trian.Address.buildnumber,
                    Street = trian.Address.Street,
                    City = trian.Address.City,
                    Specialties = trian.specialty

                };
        }

        public async Task<Ruselt> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trian = await unitofwork.getrepositer<Trianer>().GetByIdAsync(trainerId, ct);
            if(trian == null) return Ruselt.notfound("");
            var hassession= await unitofwork.getrepositer<Session>().AnyAsync(s=>s.TranerId == trainerId&&s.starttime>DateTime.Now);
            if (hassession) return Ruselt.notfound("");
            unitofwork.getrepositer<Trianer>().Delete(trian);
            var result = await unitofwork.savechangeasyn(ct);
            return result > 0 ? Ruselt.ok() : Ruselt.fil("");
        }

        public async Task<Ruselt> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trian = await unitofwork.getrepositer<Trianer>().GetByIdAsync(trainerId, ct);
            if (await unitofwork.getrepositer<Trianer>().AnyAsync(n => n.Email == model.Email, ct)) return Ruselt.notfound("");
            if (await unitofwork.getrepositer<Trianer>().AnyAsync(n => n.Phone == model.Phone, ct)) return Ruselt.notfound("");
            trian.Email = model.Email;
            trian.Phone = model.Phone;
            trian.Address.Street = model.Street;
            trian.Address.City = model.City;
            trian.Address.buildnumber = model.BuildingNumber;
            trian.specialty=model.Specialties;
            trian.UpdatedAt=DateTime.Now;
            unitofwork.getrepositer<Trianer>().Update(trian);
            var result = await unitofwork.savechangeasyn(ct);
            return result>0?Ruselt.ok():Ruselt.fil("");


        }
    }
}
