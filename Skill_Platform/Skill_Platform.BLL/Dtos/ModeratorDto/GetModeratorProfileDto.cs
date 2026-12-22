using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Dtos.ModeratorDto
{
    public class GetModeratorProfileDto
    {
        public Guid id { get; set; }
        public Guid userId { get; set; }
        public string? fullName { get; set; }
        public string? email { get; set; }
        public string designation { get; set; }
        public string? focusAreas { get; set; }
        public string? bio { get; set; }
        public string? workEmail { get; set; }
        public Guid appointedByAdminId { get; set; }
        public string? appointedByAdminName { get; set; }
        public DateTime appointedAt { get; set; }
        public DateTime? endedAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
}
