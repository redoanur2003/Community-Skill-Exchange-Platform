using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Skill_Platform.BLL.Dtos.ModeratorDto;
using Skill_Platform.BLL.Service;
using System.Security.Claims;

namespace Skill_Platform.Controllers
{
    [Route("{controller}")]
    [ApiController]
#if LOGIN_READY
    [Authorize]
#endif
    public class ModeratorController : ControllerBase
    {
        private readonly IUserService _serve;

        public ModeratorController(IUserService serve)
        {
            _serve = serve;
        }

        //After login the id comes from the signed-in user. Without login the id in the URL is used
        private Guid CurrentUser(Guid urlId)
        {
            if (User.Identity?.IsAuthenticated != true)
                return urlId;

            Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id);
            return id;
        }

        //id = user who gives the feedback
        [HttpPost("create/feedback/{id}")]
        public async Task<IActionResult> CreateFeedback(CreateFeedbackDto dto, Guid id)
        {
            var result = await _serve.CreateFeedback(dto, CurrentUser(id));

            if (result == ModeratorResult.NotFound)
                return NotFound(new { message = "User or exchange not found" });
            if (result == ModeratorResult.NotAllowed)
                return StatusCode(403, new { message = "This account is suspended" });
            if (result == ModeratorResult.Invalid)
                return BadRequest(new { message = "You can't give feedback to yourself" });
            if (result == ModeratorResult.NotParticipant)
                return StatusCode(403, new { message = "Both users must be in this exchange" });
            if (result == ModeratorResult.NotCompleted)
                return BadRequest(new { message = "This exchange is not completed yet" });
            if (result == ModeratorResult.Duplicate)
                return Conflict(new { message = "You already gave feedback for this exchange" });

            return Ok(new { message = "Feedback add successful" });
        }

        //id = user who received the feedback
        //[HttpGet("getall/feedback/{id}")]
        //public async Task<IActionResult> GetFeedbacks(Guid id, int page = 1, int pageSize = 20)
        //{
        //    var feedbacks = await _serve.GetFeedbacks(id, page, pageSize);
        //    return Ok(feedbacks);
        //}

        //id = user who submits the report
        [HttpPost("create/report/{id}")]
        public async Task<IActionResult> CreateReport(CreateReportDto dto, Guid id)
        {
            var result = await _serve.CreateReport(dto, CurrentUser(id));

            if (result == ModeratorResult.NotFound)
                return NotFound(new { message = "User or listing not found" });
            if (result == ModeratorResult.NotAllowed)
                return StatusCode(403, new { message = "This account is suspended" });

            return Ok(new { message = "Report submit successful" });
        }

        [HttpGet("getall/report/{moderatorId}")]
        public async Task<IActionResult> GetReports(Guid moderatorId, int page = 1, int pageSize = 20)
        {
            var reports = await _serve.GetReports(CurrentUser(moderatorId), page, pageSize);

            if (reports == null)
                return StatusCode(403, new { message = "You are not allowed to view reports" });

            return Ok(reports);
        }

        //id = report id
        [HttpPatch("update/report/{id}/{moderatorId}")]
        public async Task<IActionResult> UpdateReport(UpdateReportDto data, Guid id, Guid moderatorId)
        {
            var result = await _serve.UpdateReport(data, id, CurrentUser(moderatorId));

            if (result == ModeratorResult.NotFound)
                return NotFound(new { message = "Report not found" });
            if (result == ModeratorResult.NotAllowed)
                return StatusCode(403, new { message = "You are not allowed to update this report" });

            return Ok(new { message = "Report update successful" });
        }

#if !ADMIN_ROLE_READY
        //id = moderator's user id. This endpoint is removed when the Admin role change calls CreateProfile
        [HttpPost("addProfile/{id}/{adminId}")]
        public async Task<IActionResult> CreateProfile(AddModeratorProfileDto profile, Guid id, Guid adminId)
        {
            var result = await _serve.CreateProfile(profile, id, CurrentUser(adminId));

            if (result == ModeratorResult.NotFound)
                return NotFound(new { message = "User not found" });
            if (result == ModeratorResult.NotAllowed)
                return StatusCode(403, new { message = "Only admin can add a moderator profile" });
            if (result == ModeratorResult.Invalid)
                return BadRequest(new { message = "User role is not moderator" });
            if (result == ModeratorResult.Duplicate)
                return Conflict(new { message = "Moderator profile already exists" });

            return Ok(new { message = "Moderator profile add successful" });
        }
#endif

        //id = moderator's user id
        [HttpGet("profile/{id}")]
        public async Task<IActionResult> GetProfile(Guid id)
        {
            var profile = await _serve.GetProfile(id, CurrentUser(id));

            if (profile == null)
                return NotFound(new { message = "Moderator profile not found" });

            return Ok(profile);
        }

        //id = moderator's user id
        [HttpPatch("update/profile/{id}")]
        public async Task<IActionResult> UpdateProfile(UpdateModeratorProfileDto data, Guid id)
        {
            var result = await _serve.UpdateProfile(data, CurrentUser(id));

            if (result == ModeratorResult.NotFound)
                return NotFound(new { message = "Moderator profile not found" });
            if (result == ModeratorResult.NotAllowed)
                return StatusCode(403, new { message = "This account is not an active moderator" });

            return Ok(new { message = "Update successful" });
        }
    }
}
