using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Skill_Platform.DAL.Model.User
{
    public enum SkillLevel
    {
        Beginner = 0,
        Intermediate = 1,
        Advanced = 2,
    }

    public enum ModerationStatus
    {
        None = 2,
        Paused = 1,
        Remove = 0,
    }

    [Table("offerSkills")]
    public class OfferSkill
    {
        [Key]
        public Guid id { get; set; }
        public string? title { get; set; }
        public string? description { get; set; }
        [Required(ErrorMessage = "Level can't be empty value will be bigginer=0,intermediat=1,advance=2")]
        public SkillLevel level { get; set; }
        public bool isAvailable { get; set; }
        public ModerationStatus moderationStatus { get; set; }
        public bool isDeleted { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
        public Guid userId { get; set; }
        public User? user { get; set; }
        public Guid skillId { get; set; }
        public Skill? skill { get; set; }
    }
}
