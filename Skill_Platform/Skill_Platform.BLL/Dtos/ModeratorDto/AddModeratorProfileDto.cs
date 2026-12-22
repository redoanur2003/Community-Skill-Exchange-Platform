using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.ModeratorDto
{
    public class AddModeratorProfileDto
    {
        [Required(ErrorMessage = "Designation is required")]
        [StringLength(100)]
        public string designation { get; set; }

        [StringLength(300)]
        public string? focusAreas { get; set; }

        [StringLength(1000)]
        public string? bio { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [StringLength(256)]
        public string? workEmail { get; set; }
    }
}
