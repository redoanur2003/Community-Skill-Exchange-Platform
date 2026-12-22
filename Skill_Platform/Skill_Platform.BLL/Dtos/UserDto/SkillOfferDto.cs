using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class SkillOfferDto
    {
        public Guid userId { get; set; }
        public Guid skillId { get; set; }

        [Required]
        public string title { get; set; }
        public string? description { get; set; }
        [Required]
        public SkillLevel level { get; set; }
        public bool isAvailable { get; set; }
        public ModerationStatus moderationStatus { get; set; }
        public bool isDeleted { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
}
