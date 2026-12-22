using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class AddUProfiledto
    {
        [Required]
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
