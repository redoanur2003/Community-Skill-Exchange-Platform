using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.ModeratorDto
{
    public class CreateReportDto : IValidatableObject
    {
        public Guid? reportedUserId { get; set; }
        public Guid? skillOfferingId { get; set; }
        public Guid? learningRequestId { get; set; }

        [Required(ErrorMessage = "Reason is required")]
        [StringLength(100)]
        public string reason { get; set; }

        [StringLength(1500)]
        public string? details { get; set; }

        //A report must have at least one target
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (reportedUserId == null && skillOfferingId == null && learningRequestId == null)
                yield return new ValidationResult("Give at least one: reportedUserId, skillOfferingId or learningRequestId");
        }
    }
}
