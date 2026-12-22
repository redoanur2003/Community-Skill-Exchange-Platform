using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class UpdateProfile
    {
        public string? fullName {  get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? bio { get; set; }
        public string? phoneNumber { get; set; }
        public string? address { get; set; }
        public string? education { get; set; }
        public string? experience { get; set; }
    }
}
