using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserModel = Skill_Platform.DAL.Model.User.User;

namespace Skill_Platform.DAL.Model.Admin
{
    [Table("skillCategories")]
    public class SkillCategory
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Skill Category name field can't empty")]
        [StringLength(50, ErrorMessage = "Skill Category name can't longer then 50")]
        public string name { get; set; }

        [StringLength(500, ErrorMessage = "Skill Category description can't longer then 500")]
        public string? description { get; set; }

        public bool isActive { get; set; }

        public Guid userId { get; set; }

        public DateTime createdAt { get; set; }

        public DateTime? updatedAt { get; set; }

        public UserModel? user { get; set; }
        public ICollection<Skill>? Skills { get; set; }
    }
}
