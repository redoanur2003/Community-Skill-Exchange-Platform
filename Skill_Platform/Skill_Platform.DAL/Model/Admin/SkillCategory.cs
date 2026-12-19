using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserEntity = Skill_Platform.DAL.Model.User.User;

namespace Skill_Platform.DAL.Model.Admin
{
    public class SkillCategory
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public Guid CreatedByAdminId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(CreatedByAdminId))]
        public UserEntity CreatedByAdmin { get; set; } = null!;

        public ICollection<Skill> Skills { get; set; } = new List<Skill>();
    }
}
