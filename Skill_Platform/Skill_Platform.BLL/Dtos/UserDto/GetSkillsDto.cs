using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using UserModel = Skill_Platform.DAL.Model.User.User;


namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class GetSkillsDto
    {
        public string? skillName { get; set; }
        public string? description { get; set; }
        public Guid? categoryId { get; set; }
        public Guid? userId { get; set; }
        public SkillStatus? status { get; set; }
        public DateTime? CreatedAt { get; set; }
        //public SkillCategory? category { get; set; }
        //public UserModel? user { get; set; }
    }
}
