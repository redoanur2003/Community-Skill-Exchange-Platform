using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class GetSkillOfferDto
    {
        public string? title { get; set; }
        public string? description { get; set; }
        public SkillLevel level { get; set; }
        public bool? isAvailable { get; set; }
        public ModerationStatus? moderationStatus { get; set; }
        public bool? isDeleted { get; set; }
        public DateTime? createdAt { get; set; }
    }
}
