using System.ComponentModel.DataAnnotations;
using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
using UserModel = Skill_Platform.DAL.Model.User.User;


namespace Skill_Platform.BLL.Dtos
{
    public class SkillDto
    {
        [Required(ErrorMessage = "Skill name is required")]
        [StringLength(50)]
        public string skillName { get; set; }

        [StringLength(1000)]
        public string? description { get; set; }
        public string? categoryName { get; set; }
        public Guid? categoryId { get; set; }
        public Guid? userId { get; set; }
        public SkillStatus? status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public SkillCategory? category { get; set; }
        public UserModel? user { get; set; }
    }
}