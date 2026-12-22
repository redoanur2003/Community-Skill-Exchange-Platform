using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;


namespace Skill_Platform.DAL.Model.User
{
    public enum LearningRequestStatus
    {
        Open = 0,
        Paused = 1,
        Fulfilled = 2,
        Cancel = 3,
    }
    [Table("learningRequests")]
    public class LearningRequest
    {
        public Guid id { get; set; }
        public Guid userId { get; set; }
        public User? user { get; set; }
        public Guid skillId { get; set; }
        public Skill? skill { get; set; }

        [Required(ErrorMessage ="Title can't be empty")]
        public string title { get; set; }
        public string? description { get; set; }

        [Required(ErrorMessage = "desiredLevel Can't empty and value will be bigginer=0,intermediat=1,advance=2")]
        public SkillLevel desiredLevel { get; set; }

        [Required(ErrorMessage = "Can't empty and value will be open=0,paused=1,paused=2,cancel=3")]
        public LearningRequestStatus status { get; set; }
        public ModerationStatus moderationStatus { get; set; }
        public bool isDeleted { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
        
    }
}
