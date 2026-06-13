using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using gym.dal.Models;
using gym.dal.Repositoer.Interface;
using gym.Pl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Servers.Class
{
    public class Memerserver : Imemerserver
    {
        private readonly Igenericrepositer<Member> _memberRepository;
        private readonly Igenericrepositer<MeberShip> _membershipRepository;
        private readonly Igenericrepositer<Plan> _planRepository;
        private readonly Igenericrepositer<Healtyrecord> _healthRecordRepository;
        private readonly Igenericrepositer<Booking> _boohingrepositer;

        public Memerserver(Igenericrepositer<Member> memberRepository, Igenericrepositer<MeberShip> membershipRepository, Igenericrepositer<Plan> planRepository
            , Igenericrepositer<Healtyrecord> healthRecordRepository,Igenericrepositer<Booking> boohingrepositer)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _healthRecordRepository = healthRecordRepository;
            _boohingrepositer = boohingrepositer;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _memberRepository.AnyAsync(x => x.Email == model.Email, ct);
            var phoneExists = await _memberRepository.AnyAsync(x => x.Phone == model.Phone, ct);
            var member = new Member
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                dateofbirth = model.DateOfBirth,
                gender = model.Gender,
                Address = new address
                {
                    buildnumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street
                },
                healtyrecord = new Healtyrecord
                {
                    bloodtype = model.HealthRecordViewModel.BloodType,
                    Weight = model.HealthRecordViewModel.Weight,
                    Height = model.HealthRecordViewModel.Height,
                    notes = model.HealthRecordViewModel.Note
                }

            };
            var resalut = await _memberRepository.AddAsync(member);
            return resalut > 0;
        }

        public async Task<bool> deletemember(int memberid, CancellationToken ct = default)
        {
           var member=await _memberRepository.GetByIdAsync(memberid,ct);
            if (member == null) return false;
            var hasbooking=await _boohingrepositer.AnyAsync(x=>x.MemberId == memberid&&x.Session.starttime>DateTime.Now,ct);
            if (hasbooking) return false;
            var result=await _memberRepository.DeleteAsync(member);
            return result > 0;
        }

        public async Task<IEnumerable<MemberVIew>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct: ct);
            var memberViews = members.Select(m => new MemberVIew
            {
                id = m.id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Photo = m.photo,
                gender = m.gender.ToString(),
            });
            return memberViews;
        }

            public async Task<HealthRecordViewModel?> GetHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var record = await _healthRecordRepository.firstordefaultAsync(x => x.MemberId == memberId, ct: ct);
            if (record == null) return null;
            return new HealthRecordViewModel()
            {
                Height = record.Height,
                Weight = record.Weight,
                BloodType = record.bloodtype,
                Note = record.notes,
            };
        }

        public async Task<MemberVIew?> getmemberdetailsbyidaync(int Memberid, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(Memberid, ct);
            if (member == null) return null;
            var model = new MemberVIew()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                birthdate = member.dateofbirth.ToString(),
                gender = member.gender.ToString(),
                address = $"{member.Address.buildnumber} {member.Address.Street} {member.Address.City}",
            };
            var membership = await _membershipRepository.firstordefaultAsync(x => x.MeberId == Memberid && x.Enddate > DateTime.Now);
            if (membership is not null)
            {
                var plan = await _planRepository.GetByIdAsync(membership.PlanId, ct);
                model.planname = plan?.Name;
                model.membershipstratdate = membership.CreatedAt.ToString();
                model.membershipenddate = membership.Enddate.ToString();
            }
            return model;
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(memberId, ct);
            if (member == null) return null;
            return new MemberToUpdateViewModel()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.buildnumber,
                City = member.Address.City,
                Street = member.Address.Street,
                Photo = member.photo
            };
        }

        public async Task<bool> updatememberdetailsaynce(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
          var member= await _memberRepository.GetByIdAsync(id, ct);
            if (member == null) return false;
            var emailexite= await _memberRepository.AnyAsync(m=>m.Email == model.Email&&m.id !=id);
            var phoneexite = await _memberRepository.AnyAsync(m => m.Phone== model.Phone && m.id != id);
            if(emailexite|| phoneexite) return false;
            member.Email= model.Email;
            member.Phone= model.Phone;
            member.Address.Street = model.Street;
            member.Address.City = model.City;
            member.Address.buildnumber = model.BuildingNumber;
            member.UpdatedAt=DateTime.Now;
            var result= await _memberRepository.UpdateAsync(member);
            return result > 0;
        }
    }
            
            
}
