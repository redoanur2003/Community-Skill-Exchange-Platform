using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Dtos.ModeratorDto
{
    public class GetFeedbackDto
    {
        public Guid id { get; set; }
        public Guid skillExchangeId { get; set; }
        public Guid reviewerId { get; set; }
        public Guid revieweeId { get; set; }
        public int rating { get; set; }
        public string? comment { get; set; }
        public DateTime createdAt { get; set; }
    }
}
