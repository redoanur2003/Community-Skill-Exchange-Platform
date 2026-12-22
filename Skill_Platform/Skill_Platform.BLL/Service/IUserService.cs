using Skill_Platform.BLL.Dtos;
using Skill_Platform.BLL.Dtos.AdminDto;
using Skill_Platform.BLL.Dtos.ModeratorDto;
using Skill_Platform.BLL.Dtos.UserDto;
using Skill_Platform.DAL.Model.Admin;
using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Service
{
    public interface IUserService
    {
        Task<IEnumerable<GetDto>> Get();
        Task CreateUser(CreateDto user);
        Task CreatePofile(AddUProfiledto profile);
        Task<bool> Update(UserUpdateDto data, Guid id);
        Task<bool> DeleteUser(Guid id);
        //skill
        Task<bool> CreateSkill(SkillDto skill);
        Task<IEnumerable<GetSkillsDto>> GetSkill();
        Task<bool> CreateSkillOffer(SkillOfferDto offering);
        Task<IEnumerable<GetSkillOfferDto>> GetOfferSkill();
        //Learner
        Task<bool> CreateLearning(LearnerCDto learningRequest);
        Task<IEnumerable<GetLearningDto>> GetLearningRequest();
        Task<bool> ExchangeRequest(ExchangeRequestDto exchangeRequest);



        //Admin
        Task<bool> CreateCategory(CreateCategoryDto category, Guid id);
        Task<IEnumerable<GetCategoryDto>> GetCategory();

        //login
        Task<User?> Login(string email, string password);

        //moderator
        //feedback
        Task<ModeratorResult> CreateFeedback(CreateFeedbackDto feedback, Guid id);
        Task<IEnumerable<GetFeedbackDto>> GetFeedbacks(Guid id, int page, int pageSize);

        //report
        Task<ModeratorResult> CreateReport(CreateReportDto report, Guid id);
        Task<IEnumerable<GetReportDto>?> GetReports(Guid moderatorId, int page, int pageSize);
        Task<ModeratorResult> UpdateReport(UpdateReportDto data, Guid id, Guid moderatorId);

        //moderator profile
        Task<ModeratorResult> CreateProfile(AddModeratorProfileDto profile, Guid id, Guid adminId);
        Task<ModeratorResult> EndProfile(Guid id, Guid adminId);
        Task<GetModeratorProfileDto?> GetProfile(Guid id, Guid viewerId);
        Task<ModeratorResult> UpdateProfile(UpdateModeratorProfileDto data, Guid id);
    }
}
