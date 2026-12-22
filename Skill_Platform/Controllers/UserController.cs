using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Skill_Platform.BLL.Dtos;
using Skill_Platform.BLL.Dtos.AdminDto;
using Skill_Platform.BLL.Dtos.Auth;
using Skill_Platform.BLL.Dtos.UserDto;
using Skill_Platform.BLL.Service;
using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.User;
using System.Security.Claims;

namespace Skill_Platform.Controllers
{
    [Route("{controller}")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _serve;

        public UserController(IUserService serve)
        {
            _serve = serve;
        }
        public IActionResult Index()
        {
            return Ok();
        }

        //login and logout

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _serve.Login(dto.email, dto.password);
            if (user == null)
                return Unauthorized("Invalid email or password");

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
        new Claim(ClaimTypes.Email, user.email),
        new Claim(ClaimTypes.Role, user.role ?? "User")
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return Ok("Logged in");
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok("Logged out");
        }
        [Authorize]
        [HttpGet("getall")]

        public async Task<IActionResult> Get()
        {
            var users = await _serve.Get();
            return Ok(users);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateDto user)
        {
            user.createAt = DateTime.Now;
            user.isActive = true;
            user.role = "user";

            await _serve.CreateUser(user);

            return Ok(new { message = "User create successfully" });
        }

        [HttpPost("addProfile/{id}")]
        public async Task<IActionResult> createProfile(AddUProfiledto profile, Guid id)
        {
            profile.userId = id;
            await _serve.CreatePofile(profile);
            return Ok("Profile are create successfully");

        }

        [HttpPatch("update/{id}")]

        public async Task<IActionResult> Update(UserUpdateDto data, Guid id)
        {
            var result = await _serve.Update(data, id);

            if (!result)
                return NotFound();

            return Ok(new { message = "Update successful" });
        }

        [HttpDelete("delete/{id}")]

        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _serve.DeleteUser(id);

            if (!result)
                return NotFound();

            return Ok(new { message = "Delete successful" });
        }
        //skill
        [Authorize(Roles = "Admin,User")]
        [HttpPost("create/skill/{id}")]
        public async Task<IActionResult> CreateSkill(SkillDto skill, Guid id)
        {
            skill.userId = id;
            skill.CreatedAt = DateTime.Now;
            skill.status = SkillStatus.Pending;
            var result = await _serve.CreateSkill(skill);

            if (!result)
                return NotFound();

            return Ok(new { message = "Skill Added successful" });
        }
        [Authorize]
        [HttpGet("allSkill")]
        public async Task<IActionResult> GetSkill()
        {
            var data = await _serve.GetSkill();
            return Ok(data);
        }
        [Authorize(Roles = "User")]
        [HttpPost("create/skilloffer/{id}")]
        public async Task<IActionResult> CreateOfferSkill(SkillOfferDto skill, Guid id)
        {
            skill.userId = id;
            skill.createdAt = DateTime.Now;
            skill.moderationStatus = ModerationStatus.None;
            skill.isAvailable = true;
            skill.isDeleted = false;
            var result = await _serve.CreateSkillOffer(skill);

            if (!result)
                return NotFound();

            return Ok(new { message = "Offer skill is Added successful" });
        }
        [Authorize(Roles = "Admin,User")]
        [HttpGet("allOfferSkill")]
        public async Task<IActionResult> GetOfferSkill()
        {
            var data = await _serve.GetOfferSkill();
            return Ok(data);
        }

        //learning api
        [Authorize(Roles = "User")]
        [HttpPost("create/learning/{id}")]
        public async Task<IActionResult> CreateLearning(LearnerCDto learner, Guid id)
        {
            learner.userId = id;
            learner.createdAt = DateTime.Now;
            learner.moderationStatus = ModerationStatus.None;
            learner.isDeleted = false;
            var result = await _serve.CreateLearning(learner);

            if (!result)
                return NotFound();

            return Ok(new { message = "Learning request added successful" });
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet("allLearningRequest")]
        public async Task<IActionResult> GetLearningRequest()
        {
            var data = await _serve.GetLearningRequest();
            return Ok(data);
        }

        //reuest api

        [HttpPost("create/request/{id}")]
        public async Task<IActionResult> ExchangeRequest(ExchangeRequestDto exchangeRequest, Guid id)
        {
            exchangeRequest.requesterId = id;
            exchangeRequest.Status = ExchangeRequestStatus.Pending;
            var result = await _serve.ExchangeRequest(exchangeRequest);

            if (!result)
                return NotFound();

            return Ok(new { message = "Exchange Eequest send successfully" });

        }



        //Admin
        //creating category
        [Authorize(Roles = "Admin")]
        [HttpPost("create/category/{id}")]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto dto, Guid id)
        {
            dto.createdAt = DateTime.Now;
            dto.userId = id;
            dto.isActive = true;

            var result = await _serve.CreateCategory(dto, id);

            if (!result)
                return NotFound();

            return Ok(new { message = "Category add successful" });

        }

        //Update category need
        [Authorize(Roles = "Admin,User")]
        [HttpGet("allCategory")]
        public async Task<IActionResult> GetCategory()
        {
            var data = await _serve.GetCategory();
            return Ok(data);
        }
    }
}
