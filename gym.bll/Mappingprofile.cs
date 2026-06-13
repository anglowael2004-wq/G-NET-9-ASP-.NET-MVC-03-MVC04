using AutoMapper;
using gym.bll.ViewModel;
using gym.bll.ViewModel.Memberviewmodel;
using gym.dal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll
{
    public class Mappingprofile:Profile
    {
        public Mappingprofile()
        {

            mapmember();
            mapsession();
        }
        private void mapmember ()
        {
            CreateMap<Member, MemberVIew>()
                 .ForMember(dest => dest.address, opt => opt.MapFrom(src => $"{src.Address.buildnumber}-{src.Address.Street}-{src.Address.City}")).
                 ForMember(dest => dest.birthdate, opt => opt.MapFrom(src => src.dateofbirth.ToString()));
            CreateMap<Healtyrecord, HealthRecordViewModel>().ReverseMap();
            CreateMap<Member, MemberToUpdateViewModel>().ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.buildnumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));
            CreateMap<MemberToUpdateViewModel, Member>().ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.photo, opt => opt.Ignore())
                .AfterMap((dest, scr) =>
                {
                    dest.BuildingNumber = scr.Address.buildnumber;
                    dest.Street = scr.Address.Street;
                    dest.City = scr.Address.City;
                });
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(sre => new address
                {
                    buildnumber = sre.BuildingNumber,
                    Street = sre.Street,
                    City = sre.City,

                }))
                .ForMember(dest => dest.healtyrecord, opt => opt.MapFrom(src => src.HealthRecordViewModel));

        }
        private void mapsession()
        {
 CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trianer, TrainerSelectViewModel>();
            CreateMap<Category,CategorySelectViewModel>();
            CreateMap<Session, SessionViewModel>().ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Traner.Name))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.categoryname)).ReverseMap();
            CreateMap<Session,UpdateSessionViewModel>().ReverseMap();
        }

    }
}
