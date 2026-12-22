using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Skill_Platform.BLL.Dtos;
using Skill_Platform.BLL.Dtos.AdminDto;
using Skill_Platform.BLL.Dtos.ModeratorDto;
using Skill_Platform.BLL.Dtos.UserDto;
using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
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
