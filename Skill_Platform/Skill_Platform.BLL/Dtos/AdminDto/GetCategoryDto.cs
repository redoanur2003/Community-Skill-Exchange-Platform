using Skill_Platform.DAL.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.AdminDto
{
    public class GetCategoryDto
    {
        public string? name { get; set; }
        public string? description { get; set; }
        public bool? isActive { get; set; }
        public ICollection<Skill>? skill { get; set;  }
    }
}
