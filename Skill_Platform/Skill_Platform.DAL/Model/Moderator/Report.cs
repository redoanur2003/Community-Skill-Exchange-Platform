using Microsoft.EntityFrameworkCore;
using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserModel = Skill_Platform.DAL.Model.User.User;

namespace Skill_Platform.DAL.Model.Moderator
{
    public enum ReportStatus
    {
        Open = 0,
        Reviewing = 1,
        Resolved = 2,
        Dismissed = 3,
    }

    [Table("reports")]
    public class Report
    {
        [Key]
        public Guid id { get; set; }

        public Guid reporterId { get; set; }

        public Guid? reportedUserId { get; set; }

        //SkillOffering and LearningRequest models are not in the project yet. Make these foreign keys when they are added
        public Guid? skillOfferingId { get; set; }

        public Guid? learningRequestId { get; set; }

        [Required(ErrorMessage = "Reason field can't empty")]
        [StringLength(100, ErrorMessage = "Reason can't longer then 100")]
        public string reason { get; set; }

        [StringLength(1500, ErrorMessage = "Details can't longer then 1500")]
        public string? details { get; set; }

        public ReportStatus status { get; set; }

        public Guid? reviewedByModeratorId { get; set; }

        public DateTime createdAt { get; set; }

        public DateTime? resolvedAt { get; set; }

        [ForeignKey(nameof(reporterId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public UserModel? reporter { get; set; }

        [ForeignKey(nameof(reportedUserId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public UserModel? reportedUser { get; set; }

        [ForeignKey(nameof(reviewedByModeratorId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public UserModel? reviewedByModerator { get; set; }

#if LISTINGS_READY
        [ForeignKey(nameof(skillOfferingId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public SkillOffering? skillOffering { get; set; }

        [ForeignKey(nameof(learningRequestId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public LearningRequest? learningRequest { get; set; }
#endif
    }
}
