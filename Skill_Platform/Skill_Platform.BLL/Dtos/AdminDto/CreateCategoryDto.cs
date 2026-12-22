using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.AdminDto
{ 
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(50)]
        public string name { get; set; }

        [StringLength(500)]
        public string? description { get; set; }
        public bool? isActive { get; set; }

        public Guid? userId { get; set; }

        public DateTime? createdAt { get; set; }

        public DateTime? updatedAt { get; set; }
    }
}