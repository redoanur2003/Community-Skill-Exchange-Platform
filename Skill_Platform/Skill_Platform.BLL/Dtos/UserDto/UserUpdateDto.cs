using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class UserUpdateDto
    {

        public string? email { get; set; }
        public string? password { get; set; }
        
        public UpdateProfile? updateProfile { get; set; }
    }
}
