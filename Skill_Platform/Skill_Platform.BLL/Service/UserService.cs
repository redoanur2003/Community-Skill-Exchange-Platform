using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Skill_Platform.BLL.Dtos;
using Skill_Platform.BLL.Dtos.AdminDto;
using Skill_Platform.BLL.Dtos.ModeratorDto;
using Skill_Platform.BLL.Dtos.UserDto;
using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
using Skill_Platform.DAL.Model.Moderator;
using Skill_Platform.DAL.Model.User;
using Skill_Platform.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        public UserService(IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GetDto>> Get()
        {
            var data = await _repo.GetAll();
            var us = _mapper.Map<IEnumerable<GetDto>>(data);

            return us;
        }

        public async Task CreateUser(CreateDto user)
        {
            var us = _mapper.Map<User>(user);
            await _repo.Create(us);
        }

        public async Task CreatePofile(AddUProfiledto pro)
        {
            var profile = _mapper.Map<UserProfile>(pro);

            await _repo.CreatePofile(profile);
        }

        public async Task<bool> Update(UserUpdateDto dto, Guid id)
        {
            var user = await _repo.GetById(id);

            if (user == null)
            {
                return false;
            }
            if (dto.email != null)
            {
                user.email = dto.email;
            }
            if (dto.password != null)
            {
                user.password = dto.password;
            }

            if (dto.updateProfile != null)
            {
                var profile = user.userProfile;
                var uppro = dto.updateProfile;
                if (profile != null)
                {
                    if (uppro.fullName != null)
                    {
                        profile.fullName = uppro.fullName;
                    }

                    if (uppro.bio != null)
                    {
                        profile.bio = uppro.bio;
                    }
                    if (uppro.education != null)
                    {
                        profile.education = uppro.education;
                    }
                    if (uppro.experience != null)
                    {
                        profile.experience = uppro.experience;
                    }
                    if (uppro.phoneNumber != null)
                    {
                        profile.phoneNumber = uppro.phoneNumber;
                    }
                    if (uppro.ProfileImageUrl != null)
                    {
                        profile.ProfileImageUrl = uppro.ProfileImageUrl;
                    }

                }

            }

            await _repo.UpdateData();
            return true;
        }

        public async Task<bool> DeleteUser(Guid id)
        {
            var user = await _repo.GetById(id);
            if (user == null)
                return false;

            await _repo.Delete(user);
            return true;
        }
        //Skill
        public async Task<bool> CreateSkill(SkillDto skill)
        {
            var find = await _repo.FindCategory(skill.categoryName);
            if (find == null)
            {
                return false;
            }
            skill.categoryId = find.Id;
            var mapSkill = _mapper.Map<Skill>(skill);
            await _repo.CreateSkill(mapSkill);
            return true;
        }

        public async Task<IEnumerable<GetSkillsDto>> GetSkill()
        {
            var data = await _repo.GetSkill();
            var us = _mapper.Map<IEnumerable<GetSkillsDto>>(data);
            return us;
        }
        public async Task<bool> CreateSkillOffer(SkillOfferDto offer)
        {
            var find = await _repo.FindSkill(offer.title);
            if (find == null)
            {
                return false;
            }
            offer.skillId = find.id;
            var mapOffer = _mapper.Map<OfferSkill>(offer);
            await _repo.CreateSkillOffer(mapOffer);
            return true;
        }
        public async Task<IEnumerable<GetSkillOfferDto>> GetOfferSkill()
        {
            var data = await _repo.GetOfferSkill();
            var us = _mapper.Map<IEnumerable<GetSkillOfferDto>>(data);
            return us;
        }
        //learner request
        public async Task<bool> CreateLearning(LearnerCDto learningRequest)
        {
            var find = await _repo.FindSkill(learningRequest.title);
            if (find == null)
            {
                return false;
            }
            learningRequest.skillId = find.id;
            var mapLearning = _mapper.Map<LearningRequest>(learningRequest);
            await _repo.CreateLearning(mapLearning);
            return true;

        }
        public async Task<IEnumerable<GetLearningDto>> GetLearningRequest()
        {
            var data = await _repo.GetLearningRequest();
            var lr = _mapper.Map<IEnumerable<GetLearningDto>>(data);
            return lr;
        }

        //request
        public async Task<bool> ExchangeRequest(ExchangeRequestDto exchangeRequest)
        {
            // Find learning request
            var data = await _repo.FindLearn(exchangeRequest.learning);

            if (data == null)
                return false;

            exchangeRequest.LearningRequestId = data.id;
            exchangeRequest.RequestedSkillId = data.skillId;

            // Learning request owner becomes recipient
            exchangeRequest.recipientId = data.userId;

            // Find your offered skill
            if (!string.IsNullOrWhiteSpace(exchangeRequest.offer))
            {
                var offerByYou = await _repo.FindOffer(exchangeRequest.offer);

                if (offerByYou == null)
                    return false;

                exchangeRequest.OfferedSkillId = offerByYou.id;
                exchangeRequest.SkillOfferingId = offerByYou.id;
            }

            var mapExchange = _mapper.Map<ExchangeRequest>(exchangeRequest);

            await _repo.ExchangeRequest(mapExchange);

            return true;
        }


        //Admin
        public async Task<bool> CreateCategory(CreateCategoryDto category, Guid id)
        {
            var user = await _repo.GetById(id);

            if (user == null)
                return false;

            var cate = _mapper.Map<SkillCategory>(category);
            await _repo.CreateCategory(cate);
            return true;
        }
        public async Task<IEnumerable<GetCategoryDto>> GetCategory()
        {
            var data = await _repo.GetCategory();
            var us = _mapper.Map<IEnumerable<GetCategoryDto>>(data);
            return us;
        }


        //authentication
        public async Task<User?> Login(string email, string password)
        {
            var user = await _repo.FindByEmail(email);   // DAL method
            if (user == null || !user.isActive) return null;

            if (user.password != password) return null;

            return user;
        }

        //moderator
        public async Task<ModeratorResult> CreateFeedback(CreateFeedbackDto feedback, Guid id)
        {

            var reviewer = await _repo.GetById(id);
            var reviewee = await _repo.GetById(feedback.revieweeId!.Value);

            if (reviewer == null || reviewee == null)
                return ModeratorResult.NotFound;

            if (!reviewer.isActive)
                return ModeratorResult.NotAllowed;

            if (reviewer.id == reviewee.id)
                return ModeratorResult.Invalid;

            var feed = _mapper.Map<Feedback>(feedback);
            feed.reviewerId = id;
            feed.createdAt = DateTime.UtcNow;

            await _repo.CreateFeedback(feed);
            return ModeratorResult.Success;
        }

        //report
        public async Task<ModeratorResult> CreateReport(CreateReportDto report, Guid id)
        {
            var reporter = await _repo.GetById(id);

            if (reporter == null)
                return ModeratorResult.NotFound;

            if (!reporter.isActive)
                return ModeratorResult.NotAllowed;

            if (report.reportedUserId != null && await _repo.GetById(report.reportedUserId.Value) == null)
                return ModeratorResult.NotFound;

            if (report.skillOfferingId != null && !await _repo.HasSkillOffering(report.skillOfferingId.Value))
                return ModeratorResult.NotFound;

            if (report.learningRequestId != null && !await _repo.HasLearningRequest(report.learningRequestId.Value))
                return ModeratorResult.NotFound;

            var rep = _mapper.Map<Report>(report);
            rep.reporterId = id;
            rep.status = ReportStatus.Open;
            rep.createdAt = DateTime.UtcNow;

            await _repo.CreateReport(rep);
            return ModeratorResult.Success;
        }

        //returns null when the user is not a moderator or admin
        public async Task<IEnumerable<GetReportDto>?> GetReports(Guid moderatorId, int page, int pageSize)
        {
            var moderator = await _repo.GetById(moderatorId);

            if (!await CanManageReports(moderator))
                return null;

            return _mapper.Map<IEnumerable<GetReportDto>>(moderator);
        }

        public async Task<ModeratorResult> UpdateReport(UpdateReportDto data, Guid id, Guid moderatorId)
        {
            var moderator = await _repo.GetById(moderatorId);

            if (!await CanManageReports(moderator))
                return ModeratorResult.NotAllowed;

            var report = await _repo.GetReportById(id);

            if (report == null)
                return ModeratorResult.NotFound;

            //A moderator can't moderate another moderator or admin. Only an admin can
            if (report.reportedUserId != null && !HasRole(moderator, "admin"))
            {
                var reported = await _repo.GetById(report.reportedUserId.Value);
                if (HasRole(reported, "moderator") || HasRole(reported, "admin"))
                    return ModeratorResult.NotAllowed;
            }

            report.status = data.status!.Value;
            report.reviewedByModeratorId = moderatorId;

            if (report.status == ReportStatus.Resolved || report.status == ReportStatus.Dismissed)
                report.resolvedAt = DateTime.UtcNow;
            else
                report.resolvedAt = null;

            await _repo.UpdateData();
            return ModeratorResult.Success;
        }

        //moderator profile
        public async Task<ModeratorResult> CreateProfile(AddModeratorProfileDto profile, Guid id, Guid adminId)
        {
            var admin = await _repo.GetById(adminId);

            if (admin == null || !admin.isActive || !HasRole(admin, "admin"))
                return ModeratorResult.NotAllowed;

            var user = await _repo.GetById(id);

            if (user == null)
                return ModeratorResult.NotFound;

            if (!HasRole(user, "moderator"))
                return ModeratorResult.Invalid;

            var old = await _repo.GetProfile(id);

            if (old != null && old.endedAt == null)
                return ModeratorResult.Duplicate;

            //Same user is promoted again, so open the old profile
            if (old != null)
            {
                old.designation = profile.designation;
                old.appointedByAdminId = adminId;
                old.appointedAt = DateTime.UtcNow;
                old.endedAt = null;

                await _repo.UpdateData();
                return ModeratorResult.Success;
            }

            var pro = _mapper.Map<ModeratorProfile>(profile);
            pro.userId = id;
            pro.appointedByAdminId = adminId;
            pro.appointedAt = DateTime.UtcNow;

            await _repo.CreateProfile(pro);
            return ModeratorResult.Success;
        }

        //The Admin role change calls this when a moderator is demoted. The profile is kept, not deleted
        public async Task<ModeratorResult> EndProfile(Guid id, Guid adminId)
        {
            var admin = await _repo.GetById(adminId);

            if (admin == null || !admin.isActive || !HasRole(admin, "admin"))
                return ModeratorResult.NotAllowed;

            var profile = await _repo.GetProfile(id);

            if (profile == null)
                return ModeratorResult.NotFound;

            if (profile.endedAt != null)
                return ModeratorResult.Invalid;

            profile.endedAt = DateTime.UtcNow;

            await _repo.UpdateData();
            return ModeratorResult.Success;
        }

        public async Task<GetModeratorProfileDto?> GetProfile(Guid id, Guid viewerId)
        {
            var profile = await _repo.GetProfile(id);

            if (profile == null)
                return null;

            var data = _mapper.Map<GetModeratorProfileDto>(profile);

            //Only the owner and admins can see the work email
            if (viewerId != id && !HasRole(await _repo.GetById(viewerId), "admin"))
                data.workEmail = null;

            return data;
        }

        public async Task<ModeratorResult> UpdateProfile(UpdateModeratorProfileDto dto, Guid id)
        {
            var profile = await _repo.GetProfile(id);

            if (profile == null)
                return ModeratorResult.NotFound;

            if (profile.endedAt != null || !profile.user!.isActive || !HasRole(profile.user, "moderator"))
                return ModeratorResult.NotAllowed;

            if (dto.designation != null)
            {
                profile.designation = dto.designation;
            }
            if (dto.focusAreas != null)
            {
                profile.focusAreas = dto.focusAreas;
            }
            if (dto.bio != null)
            {
                profile.bio = dto.bio;
            }
            if (dto.workEmail != null)
            {
                profile.workEmail = dto.workEmail;
            }
            profile.updatedAt = DateTime.UtcNow;

            await _repo.UpdateData();
            return ModeratorResult.Success;
        }

        //An admin has every permission. A moderator needs the ManageReports permission
        private async Task<bool> CanManageReports(User? user)
        {
            if (user == null || !user.isActive)
                return false;

            if (HasRole(user, "admin"))
                return true;

            return HasRole(user, "moderator") && await _repo.HasPermission(user.id, "ManageReports");
        }

        private static bool HasRole(User? user, string role)
        {
            return string.Equals(user?.role, role, StringComparison.OrdinalIgnoreCase);
        }      
    }
}
