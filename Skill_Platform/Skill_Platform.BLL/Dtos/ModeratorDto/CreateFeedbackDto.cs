using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.ModeratorDto
{
    public class CreateFeedbackDto
    {
        [Required(ErrorMessage = "Skill exchange id is required")]
        public Guid? skillExchangeId { get; set; }

        [Required(ErrorMessage = "Reviewee id is required")]
        public Guid? revieweeId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be 1 to 5")]
        public int rating { get; set; }

        [StringLength(1000)]
        public string? comment { get; set; }
    }
}
