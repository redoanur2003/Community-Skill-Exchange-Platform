using Skill_Platform.BLL.Dtos.UserDto;
using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Dtos
{
    public class GetDto
    {
        public Guid id {  get; set; }
        public string email { get; set; }
        public string role { get; set; }
        public bool isActive { get; set; }
        public DateTime createAt { get; set; }
        public GetProfileDto? userProfile { get; set; }
    }
}
