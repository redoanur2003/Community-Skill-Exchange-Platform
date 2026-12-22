using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Skill_Platform.DAL.Model.User
{
    [Table("users")]
    public class User
    {
        [Key]
        public Guid id { get; set; }

        [Required(ErrorMessage = "Email Field can't empty")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [RegularExpression(@"^[a-zA-Z0-9._#%&-]+@gmail\.com", ErrorMessage = "Invalid formation.Like:XXXX@gmail.com")]
        public string email { get; set; }
        [Required(ErrorMessage = "Password Field can't empty")]
        [MinLength(6, ErrorMessage = "Password length minimum 6")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", ErrorMessage = "Invalid formation.At least one samll latter,one capital,one number.")]
        public string password { get; set; }
        public string? role { get; set; }
        public bool isActive { get; set; }
        public DateTime createAt { get; set; }

        public UserProfile? userProfile { get; set; }

        public ICollection<OfferSkill> offerings { get; set; } = new List<OfferSkill>();
        public ICollection<LearningRequest> learningRequests { get; set; } = new List<LearningRequest>();
        public ICollection<ExchangeRequest> sentRequests { get; set; } = new List<ExchangeRequest>();
        public ICollection<ExchangeRequest> receivedRequests { get; set; } = new List<ExchangeRequest>();

    }
}
