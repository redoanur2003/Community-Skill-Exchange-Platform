using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Skill_Platform.DAL.Model.User
{
    [Table("UserProfiles")]
    public class UserProfile
    {
        [Key]
        public Guid id { get; set; }
        [Required(ErrorMessage = "FullName Field can't empty")]
        [StringLength(50,ErrorMessage = "Full Name length must be in 50 latter.")]
        public string fullName { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? bio { get; set; }
        public string? phoneNumber { get; set; }
        public string? address { get; set; }
        public string? education { get; set; }
        public string? experience { get; set; }
        public Guid userId { get; set; }

        public User? user { get; set; }


    }
}
