using AutoMapper;
using Skill_Platform.BLL.Dtos;
using Skill_Platform.BLL.Dtos.AdminDto;
using Skill_Platform.BLL.Dtos.ModeratorDto;
using Skill_Platform.BLL.Dtos.UserDto;
using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
using Skill_Platform.DAL.Model.Moderator;
using Skill_Platform.DAL.Model.User;

namespace Skill_Platform.BLL.Mapper
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<CreateDto,User>();
            CreateMap<User,GetDto>();
            CreateMap<AddUProfiledto, UserProfile>();
            CreateMap<UserProfile, GetProfileDto>();
            CreateMap<SkillDto, Skill>();
            CreateMap<Skill, GetSkillsDto>();
            CreateMap<SkillOfferDto, OfferSkill>();
            CreateMap<OfferSkill, GetSkillOfferDto>();
            CreateMap<LearnerCDto, LearningRequest>();
            CreateMap<LearningRequest,GetLearningDto>();
            CreateMap<ExchangeRequestDto, ExchangeRequest>();


            //admin
            CreateMap<CreateCategoryDto, SkillCategory>();
            CreateMap<SkillCategory,GetCategoryDto>();

            //moderator
            CreateMap<CreateFeedbackDto, Feedback>();
            CreateMap<Feedback, GetFeedbackDto>();
            CreateMap<CreateReportDto, Report>();
            CreateMap<Report, GetReportDto>();
            CreateMap<AddModeratorProfileDto, ModeratorProfile>();
            CreateMap<ModeratorProfile, GetModeratorProfileDto>()
                .ForMember(d => d.fullName, o => o.MapFrom(s => s.user!.userProfile!.fullName))
                .ForMember(d => d.email, o => o.MapFrom(s => s.user!.email))
                .ForMember(d => d.appointedByAdminName, o => o.MapFrom(s => s.appointedByAdmin!.userProfile!.fullName));



        }
    }
}
