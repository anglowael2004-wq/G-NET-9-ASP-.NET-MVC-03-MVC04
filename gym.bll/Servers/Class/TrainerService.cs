using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using gym.dal.Models;
using gym.dal.Repositoer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Servers.Class
{
    public class TrainerService:ITrainerService
    {
        private readonly Igenericrepositer<Session> repositer;
        private readonly Igenericrepositer<Trianer> _TRIANrepositer;
        public TrainerService(Igenericrepositer<Session> igenericrepositer, Igenericrepositer<Trianer> igenericrepositer1)
        {
repositer = igenericrepositer;
            _TRIANrepositer = igenericrepositer1;
        }

        public async Task<int> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
           if(await _TRIANrepositer.AnyAsync(n=>n.Email==model.Email,ct)) return 0;
            if (await _TRIANrepositer.AnyAsync(n => n.Phone == model.Phone, ct)) return 0;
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
            var result= await _TRIANrepositer.AddAsync(trainer);
            return result ;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
           var trainer= await _TRIANrepositer.GetAllAsync(ct:ct);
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
            var trainer = await _TRIANrepositer.GetByIdAsync(trainerId, ct);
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
          var trian=await _TRIANrepositer.GetByIdAsync(trainerId,ct);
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
                    Specialties = trian.specialty.ToString(),

                };
        }

        public async Task<int> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trian = await _TRIANrepositer.GetByIdAsync(trainerId, ct);
            if(trian == null) return 0;
            var hassession= await repositer.AnyAsync(s=>s.TranerId == trainerId&&s.starttime>DateTime.Now);
            if (hassession) return 0;
            var result= await _TRIANrepositer.DeleteAsync(trian);
            return result ;
        }

        public async Task<int> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trian = await _TRIANrepositer.GetByIdAsync(trainerId, ct);
            if (await _TRIANrepositer.AnyAsync(n => n.Email == model.Email, ct)) return 0;
            if (await _TRIANrepositer.AnyAsync(n => n.Phone == model.Phone, ct)) return 0;
            trian.Email = model.Email;
            trian.Phone = model.Phone;
            trian.Address.Street = model.Street;
            trian.Address.City = model.City;
            trian.Address.buildnumber = model.BuildingNumber;
            trian.specialty=model.Specialties;
            trian.UpdatedAt=DateTime.Now;
            var result= await _TRIANrepositer.UpdateAsync(trian);
            return result;


        }
    }
}
