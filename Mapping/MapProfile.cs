using AutoMapper;
using Internet_Programciligi.Models;
using Internet_Programciligi.ViewModels;

namespace Internet_Programciligi.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Homework, HomeworkViewModel>().ReverseMap();
            CreateMap<User, AdminUserViewModel>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<RegisterViewModel, User>().ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username));
            CreateMap<User, UserRoleViewModel>().ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
