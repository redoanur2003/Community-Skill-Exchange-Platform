using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class GetLearningDto
    {
        public string? title { get; set; }
        public string? description { get; set; }
        public SkillLevel? desiredLevel { get; set; }
        public LearningRequestStatus? status { get; set; }
        public DateTime? createdAt { get; set; }
    }
}
