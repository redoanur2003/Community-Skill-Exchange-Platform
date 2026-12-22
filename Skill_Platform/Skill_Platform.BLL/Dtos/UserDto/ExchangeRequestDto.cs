using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Skill_Platform.BLL.Dtos.UserDto
{
    public class ExchangeRequestDto
    {
        [Required] 
        public string? learning { get; set; }
        public string? offer { get; set; }
        public Guid? requesterId { get; set; }
        public Guid? recipientId { get; set; }
        public Guid? RequestedSkillId { get; set; }
        public Guid? OfferedSkillId { get; set; }
        public Guid? SkillOfferingId { get; set; }
        public Guid? LearningRequestId { get; set; }
        public ExchangeRequestStatus? Status { get; set; }
        [StringLength(1000)] public string? Message { get; set; }
    }
}
