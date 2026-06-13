using AutoMapper;
using gym.bll.Comment;
using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using gym.dal.Models;
using gym.dal.Repositoer.classs;
using gym.dal.Repositoer.Interface;
using gym.Pl.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
        private readonly Unitofwork unitofwork;
        private readonly IMapper mapper;
        private readonly Iattchmentserver iattchmentserver;

        public Memerserver(Unitofwork unitofwork,IMapper mapper , Iattchmentserver iattchmentserver)
        {
    
            this.unitofwork = unitofwork;
            this.mapper = mapper;
            this.iattchmentserver = iattchmentserver;
        }

        

        public async Task<Ruselt> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var emailExists = await unitofwork.getrepositer<Member>(). AnyAsync(x => x.Email == model.Email, ct);
            var phoneExists = await unitofwork.getrepositer<Member>(). AnyAsync(x => x.Phone == model.Phone, ct);
            if (emailExists && phoneExists) return Ruselt.notfound("");
            var storedphotoname = await iattchmentserver.Uploadasan(model.photo.OpenReadStream(), model.photo.FileName, "Memberphoto",ct);
            if (string.IsNullOrWhiteSpace(storedphotoname)) return Ruselt.notfound("");

            var member = mapper.Map<Member>(model);
            member.photo = storedphotoname;
             unitofwork.getrepositer<Member>().Add(member);
            var resalut = await unitofwork.savechangeasyn(ct);
        if(resalut>0)
            {
                return Ruselt.ok();
            }
        else
            {
                iattchmentserver.delete(storedphotoname, "Memberphoto");
                return Ruselt.fil("");
            }
        }

        public async Task<Ruselt> deletemember(int memberid, CancellationToken ct = default)
        {
            var member = await unitofwork.getrepositer<Member>().GetByIdAsync(memberid, ct);
            if (member == null) return Ruselt.notfound("");
            var hasbooking = await unitofwork.getrepositer<Booking>().AnyAsync(x => x.MemberId == memberid && x.Session.starttime > DateTime.Now, ct);
            if (hasbooking) return Ruselt.notfound("");
        
           unitofwork.getrepositer<Member>().Delete(member);
            var result = await unitofwork.savechangeasyn(ct);
            return  result > 0?Ruselt.ok():Ruselt.fil("");
        }

        public async Task<IEnumerable<MemberVIew>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await unitofwork.getrepositer<Member>().GetAllAsync(ct: ct);
            var memberViews = mapper.Map<IEnumerable<Member>, IEnumerable<MemberVIew>>(members);
            return memberViews;
        }

            public async Task<HealthRecordViewModel?> GetHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var record = await unitofwork.getrepositer<Healtyrecord>().firstordefaultAsync(x => x.MemberId == memberId, ct: ct);
            if (record == null) return null;
            return mapper.Map<Healtyrecord,HealthRecordViewModel>(record);
        }

        public async Task<MemberVIew?> getmemberdetailsbyidaync(int Memberid, CancellationToken ct = default)
        {
            var member = await unitofwork.getrepositer<Member>().GetByIdAsync(Memberid, ct);
            if (member == null) return null;
            var model = mapper.Map<Member,MemberVIew>(member);
            var membership = await unitofwork.getrepositer<MeberShip>().firstordefaultAsync(x => x.MeberId == Memberid && x.Enddate > DateTime.Now);
            if (membership is not null)
            {
                var plan = await unitofwork.getrepositer<Plan>().GetByIdAsync(membership.PlanId, ct);
                model.planname = plan?.Name;
                model.membershipstratdate = membership.CreatedAt.ToString();
                model.membershipenddate = membership.Enddate.ToString();
            }
            return model;
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await unitofwork.getrepositer<Member>().GetByIdAsync(memberId, ct);
            if (member == null) return null;
            return mapper.Map<Member, MemberToUpdateViewModel>(member);
        }

        public async Task<Ruselt> updatememberdetailsaynce(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
          var member= await unitofwork.getrepositer<Member>().GetByIdAsync(id, ct);
            if (member == null) return Ruselt.notfound("");
            var emailexite= await unitofwork.getrepositer<Member>().AnyAsync(m=>m.Email == model.Email&&m.id !=id);
            var phoneexite = await unitofwork.getrepositer<Member>().AnyAsync(m => m.Phone== model.Phone && m.id != id);
            if(emailexite|| phoneexite) return Ruselt.notfound("");
            mapper.Map(model, member);
            member.UpdatedAt=DateTime.Now;
            unitofwork.getrepositer<Member>().Update(member);
            var result = await unitofwork.savechangeasyn(ct);
            return result > 0?Ruselt.ok():Ruselt.fil("");
        }
    }
            
            
}
