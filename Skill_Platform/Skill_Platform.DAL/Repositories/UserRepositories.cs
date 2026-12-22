using Microsoft.EntityFrameworkCore;
using Skill_Platform.DAL.EF;
using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
using Skill_Platform.DAL.Model.Moderator;
using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly PlatformDbContext _context;
        public UserRepository(PlatformDbContext context)
        {
            _context = context;
        }
        //Call the function You create at IUserRepositories and do the oparetion

        public async Task Create(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            return await _context.Users.Include(u => u.userProfile).ToListAsync();
        }

        public async Task CreatePofile(UserProfile profile)
        {
            await _context.userProfiles.AddAsync(profile);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetById(Guid id)
        {
            return await _context.Users.Include(p => p.userProfile).FirstOrDefaultAsync(u => u.id == id);
        }

        public async Task UpdateData()
        {
            await _context.SaveChangesAsync();
        }

        public async Task Delete(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        //skill
        public async Task<SkillCategory?> FindCategory(string categoryName)
        {

            return await _context.skillCategories.FirstOrDefaultAsync(c => c.name == categoryName);
        }
        public async Task<Skill?> FindSkill(string skillName)
        {

            return await _context.skills.FirstOrDefaultAsync(s => s.skillName == skillName);
        }
        public async Task CreateSkill(Skill skill)
        {
            await _context.skills.AddAsync(skill);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Skill>> GetSkill()
        {
            // return await _context.skills.Include(s => s.category).ToListAsync();
            return await _context.skills.ToListAsync();

        }

        public async Task CreateSkillOffer(OfferSkill offering)
        {
            await _context.offerSkills.AddAsync(offering);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<OfferSkill>> GetOfferSkill()
        {
            // return await _context.skills.Include(s => s.category).ToListAsync();
            return await _context.offerSkills.ToListAsync();

        }

        public async Task CreateLearning(LearningRequest learningRequest)
        {
            await _context.learningRequests.AddAsync(learningRequest);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<LearningRequest>> GetLearningRequest()
        {
            // return await _context.skills.Include(s => s.category).ToListAsync();
            return await _context.learningRequests.ToListAsync();

        }
        public async Task<LearningRequest?> FindLearn(string s)
        {
            return await _context.learningRequests.FirstOrDefaultAsync(l => l.title == s);
        }
        public async Task<OfferSkill?> FindOffer(string o)
        {
            return await _context.offerSkills.FirstOrDefaultAsync(l => l.title == o);
        }

        //request
        public async Task ExchangeRequest(ExchangeRequest exchangeRequest)
        {
            await _context.exchangeRequests.AddAsync(exchangeRequest);
            await _context.SaveChangesAsync();
        }

        //Admin
        public async Task CreateCategory(SkillCategory category)
        {
            await _context.skillCategories.AddAsync(category);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<SkillCategory>> GetCategory()
        {
            return await _context.skillCategories.Include(s => s.Skills).ToListAsync();

        }

        //Login

        public async Task<User?> FindByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.email == email);
        }

        //Moderator

        public async Task CreateFeedback(Feedback feedback)
        {
            await _context.feedbacks.AddAsync(feedback);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasFeedback(Guid skillExchangeId, Guid reviewerId)
        {
            return await _context.feedbacks.AnyAsync(f => f.skillExchangeId == skillExchangeId && f.reviewerId == reviewerId);
        }

        public async Task<IEnumerable<Feedback>> GetFeedbacks(Guid revieweeId, int page, int pageSize)
        {
            return await _context.feedbacks
                .Where(f => f.revieweeId == revieweeId)
                .OrderByDescending(f => f.createdAt)
                .ThenBy(f => f.id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        //report
        public async Task CreateReport(Report report)
        {
            await _context.reports.AddAsync(report);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Report>> GetReports(int page, int pageSize)
        {
            return await _context.reports
                .OrderByDescending(r => r.createdAt)
                .ThenBy(r => r.id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Report?> GetReportById(Guid id)
        {
            return await _context.reports.FirstOrDefaultAsync(r => r.id == id);
        }

        //moderator profile
        public async Task CreateProfile(ModeratorProfile profile)
        {
            await _context.moderatorProfiles.AddAsync(profile);
            await _context.SaveChangesAsync();
        }

        public async Task<ModeratorProfile?> GetProfile(Guid userId)
        {
            return await _context.moderatorProfiles
                .Include(p => p.user).ThenInclude(u => u!.userProfile)
                .Include(p => p.appointedByAdmin).ThenInclude(u => u!.userProfile)
                .FirstOrDefaultAsync(p => p.userId == userId);
        }

        //public async Task UpdateData()
        //{
        //    await _context.SaveChangesAsync();
        //}

        //These checks need models from the other parts. Until a part is ready, its check always passes.
        //Turn a part on in Directory.Build.props

#if SKILL_EXCHANGE_READY
        public async Task<bool> HasExchange(Guid id)
        {
            return await _context.Set<SkillExchange>().FindAsync(id) != null;
        }

        public async Task<bool> IsExchangeBetween(Guid id, Guid firstUserId, Guid secondUserId)
        {
            var exchange = await _context.Set<SkillExchange>().FindAsync(id);
            return exchange != null
                && ((exchange.learnerId == firstUserId && exchange.mentorId == secondUserId)
                || (exchange.learnerId == secondUserId && exchange.mentorId == firstUserId));
        }

        public async Task<bool> IsExchangeCompleted(Guid id)
        {
            var exchange = await _context.Set<SkillExchange>().FindAsync(id);
            return exchange != null && exchange.status.ToString() == "Completed";
        }
#else
        public Task<bool> HasExchange(Guid id) => Task.FromResult(true);
        public Task<bool> IsExchangeBetween(Guid id, Guid firstUserId, Guid secondUserId) => Task.FromResult(true);
        public Task<bool> IsExchangeCompleted(Guid id) => Task.FromResult(true);
#endif

#if LISTINGS_READY
        public async Task<bool> HasSkillOffering(Guid id)
        {
            return await _context.Set<SkillOffering>().FindAsync(id) != null;
        }

        public async Task<bool> HasLearningRequest(Guid id)
        {
            return await _context.Set<LearningRequest>().FindAsync(id) != null;
        }
#else
        public Task<bool> HasSkillOffering(Guid id) => Task.FromResult(true);
        public Task<bool> HasLearningRequest(Guid id) => Task.FromResult(true);
#endif

#if PERMISSION_READY
        public async Task<bool> HasPermission(Guid moderatorId, string permission)
        {
            var permissions = await _context.Set<ModeratorPermission>()
                .Where(p => p.moderatorId == moderatorId && p.revokedAt == null)
                .ToListAsync();

            return permissions.Any(p => p.permission.ToString() == permission);
        }
#else
        public Task<bool> HasPermission(Guid moderatorId, string permission) => Task.FromResult(true);
#endif
    }
}
