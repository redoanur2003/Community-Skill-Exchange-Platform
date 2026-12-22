using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserModel = Skill_Platform.DAL.Model.User.User;

namespace Skill_Platform.DAL.Model.Moderator
{
    [Table("moderatorProfiles")]
    [Index(nameof(userId), IsUnique = true)]
    public class ModeratorProfile
    {
        [Key]
        public Guid id { get; set; }

        public Guid userId { get; set; }

        [Required(ErrorMessage = "Designation field can't empty")]
        [StringLength(100, ErrorMessage = "Designation can't longer then 100")]
        public string designation { get; set; }

        [StringLength(300, ErrorMessage = "Focus areas can't longer then 300")]
        public string? focusAreas { get; set; }

        [StringLength(1000, ErrorMessage = "Bio can't longer then 1000")]
        public string? bio { get; set; }

        [StringLength(256, ErrorMessage = "Work email can't longer then 256")]
        public string? workEmail { get; set; }

        public Guid appointedByAdminId { get; set; }

        public DateTime appointedAt { get; set; }

        public DateTime? endedAt { get; set; }

        public DateTime? updatedAt { get; set; }

        [ForeignKey(nameof(userId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public UserModel? user { get; set; }

        [ForeignKey(nameof(appointedByAdminId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public UserModel? appointedByAdmin { get; set; }
    }
}
