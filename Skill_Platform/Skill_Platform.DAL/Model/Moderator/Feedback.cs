using Microsoft.EntityFrameworkCore;
using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserModel = Skill_Platform.DAL.Model.User.User;

namespace Skill_Platform.DAL.Model.Moderator
{
    [Table("feedbacks")]
    [Index(nameof(reviewerId), IsUnique = true)]
    public class Feedback
    {
        [Key]
        public Guid id { get; set; }

        public Guid reviewerId { get; set; }

        public Guid revieweeId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be 1 to 5")]
        public int rating { get; set; }

        [StringLength(1000, ErrorMessage = "Comment can't longer then 1000")]
        public string? comment { get; set; }

        public DateTime createdAt { get; set; }

        [ForeignKey(nameof(reviewerId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public UserModel? reviewer { get; set; }

        [ForeignKey(nameof(revieweeId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public UserModel? reviewee { get; set; }

#if SKILL_EXCHANGE_READY
        [ForeignKey(nameof(skillExchangeId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public SkillExchange? skillExchange { get; set; }
#endif
    }
}
