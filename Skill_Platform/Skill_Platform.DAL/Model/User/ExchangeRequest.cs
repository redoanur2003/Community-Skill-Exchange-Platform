using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Skill_Platform.DAL.Model.User;

namespace Skill_Platform.DAL.Model.User
{
    public enum ExchangeRequestStatus
    {
        Pending = 2,
        Approved = 1,
        Rejected = 0,
        Cancel=3
    }
    [Table("exchangeRequests")]
    public class ExchangeRequest
    {
        public Guid id { get; set; }
        public Guid requesterId { get; set; }
        public User? requester { get; set; }
        public Guid recipientId { get; set; }
        public User? recipient { get; set; }
        public Guid? learningRequestId { get; set; }
        public LearningRequest? learningRequest { get; set; }
        public Guid? skillOfferingId { get; set; }
        public OfferSkill? SkillOffering { get; set; }
        public Guid requestedSkillId { get; set; }
        public Skill lequestedSkill { get; set; }
        public Guid? offeredSkillId { get; set; }
        public Skill? OfferedSkill { get; set; }
        public string? message { get; set; }
        public ExchangeRequestStatus Status { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime? respondedAt { get; set; }
    }
}
