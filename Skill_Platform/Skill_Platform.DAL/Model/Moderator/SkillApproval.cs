using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserEntity = Skill_Platform.DAL.Model.User.User;

namespace Skill_Platform.DAL.Model.Moderator
{
    public enum SkillApprovalDecision
    {
        Approved,
        Rejected
    }

    public class SkillApproval
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid SkillId { get; set; }

        [Required]
        public Guid ModeratorId { get; set; }

        [Required]
        public SkillApprovalDecision Decision { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(SkillId))]
        public Skill Skill { get; set; } = null!;

        [ForeignKey(nameof(ModeratorId))]
        public UserEntity Moderator { get; set; } = null!;
    }
}
