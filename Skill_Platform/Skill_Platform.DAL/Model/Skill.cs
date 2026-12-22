using Skill_Platform.DAL.Model.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserModel = Skill_Platform.DAL.Model.User.User;

namespace Skill_Platform.DAL.Model
{
    public enum SkillStatus
    {
        Pending = 2,
        Approved = 1,
        Rejected = 0,
    }

    [Table("skills")]
    public class Skill
    {
        [Key]
        public Guid id { get; set; }

        [Required(ErrorMessage = "Skill name field can't empty")]
        [StringLength(50, ErrorMessage = "Skill name can't longer then 50")]
        public string skillName { get; set; }

        [StringLength(1000, ErrorMessage = "Skill d can't longer then 1000")]
        public string? description { get; set; }

        public Guid categoryId { get; set; }
        public Guid userId { get; set; }
        public SkillStatus status { get; set; }
        public DateTime CreatedAt { get; set; }
        public UserModel? user { get; set; }
        public SkillCategory? category { get; set; }
    }
}
