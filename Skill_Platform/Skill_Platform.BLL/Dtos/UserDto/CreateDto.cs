using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class CreateDto
    {
        [Required(ErrorMessage = "Email Field can't empty")]
       
        public string email { get; set; }
        [Required(ErrorMessage = "Password Field can't empty")]
        public string password { get; set; }
        public string? role { get; set; }
        public bool? isActive { get; set; }
        public DateTime? createAt { get; set; }
        public UserProfile? userProfile { get; set; }
    }
}
