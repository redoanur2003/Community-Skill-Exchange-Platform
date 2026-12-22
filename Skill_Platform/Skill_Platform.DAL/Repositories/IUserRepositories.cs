using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
using Skill_Platform.DAL.Model.Moderator;
using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.DAL.Repositories
{
    public interface IUserRepository
    {
        //Create folder for endpoints
        Task<IEnumerable<User>> GetAll();
        Task Create(User user);
        Task CreatePofile(UserProfile profile);
        Task<User?> GetById(Guid id);
        Task UpdateData();
        Task Delete(User user);
        Task CreateCategory(SkillCategory category);
        Task<IEnumerable<SkillCategory>> GetCategory();

        //skill 
        Task CreateSkill(Skill skill);
        Task<IEnumerable<Skill>> GetSkill();
        Task<SkillCategory?> FindCategory(string categoryName);
        Task<Skill?> FindSkill(string categoryName);
        Task<LearningRequest?> FindLearn(string learn);
        Task<OfferSkill?> FindOffer(string o);
        Task CreateSkillOffer(OfferSkill offering);
        Task<IEnumerable<OfferSkill>> GetOfferSkill();
        //learner
        Task CreateLearning(LearningRequest learningRequest);
        Task<IEnumerable<LearningRequest>> GetLearningRequest();
        //request
        Task ExchangeRequest(ExchangeRequest exchangeRequest);


        //login
        Task<User?> FindByEmail(string email);

        //modarator
        Task CreateFeedback(Feedback feedback);
        Task<bool> HasFeedback(Guid skillExchangeId, Guid reviewerId);
        Task<IEnumerable<Feedback>> GetFeedbacks(Guid revieweeId, int page, int pageSize);

        //report
        Task CreateReport(Report report);
        Task<IEnumerable<Report>> GetReports(int page, int pageSize);
        Task<Report?> GetReportById(Guid id);

        //moderator profile
        Task CreateProfile(ModeratorProfile profile);
        Task<ModeratorProfile?> GetProfile(Guid userId);

       // Task UpdateData();

        //checks that need the other parts of the project
        Task<bool> HasExchange(Guid id);
        Task<bool> IsExchangeBetween(Guid id, Guid firstUserId, Guid secondUserId);
        Task<bool> IsExchangeCompleted(Guid id);
        Task<bool> HasSkillOffering(Guid id);
        Task<bool> HasLearningRequest(Guid id);
        Task<bool> HasPermission(Guid moderatorId, string permission);


    }
}
