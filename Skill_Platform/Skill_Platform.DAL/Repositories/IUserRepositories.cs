using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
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


    }
}
