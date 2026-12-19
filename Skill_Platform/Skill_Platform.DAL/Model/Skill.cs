using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Skill_Platform.DAL.Model.Admin;
using Skill_Platform.DAL.Model.Moderator;
using UserEntity = Skill_Platform.DAL.Model.User.User;

namespace Skill_Platform.DAL.Model
{
    public enum SkillStatus
    {
        Pending,
        Approved,
        Rejected,
        Retired
    }

    public class Skill
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public Guid? CategoryId { get; set; }

        public Guid? CreatedById { get; set; }

        [Required]
        public SkillStatus Status { get; set; } = SkillStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(CategoryId))]
        public SkillCategory? Category { get; set; }

        [ForeignKey(nameof(CreatedById))]
        public UserEntity? CreatedBy { get; set; }

        public ICollection<SkillApproval> SkillApprovals { get; set; } = new List<SkillApproval>();
    }
}
