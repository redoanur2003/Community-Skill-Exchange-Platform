using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Dtos.ModeratorDto
{
    public class GetReportDto
    {
        public Guid id { get; set; }
        public Guid reporterId { get; set; }
        public Guid? reportedUserId { get; set; }
        public Guid? skillOfferingId { get; set; }
        public Guid? learningRequestId { get; set; }
        public string reason { get; set; }
        public string? details { get; set; }
        public string status { get; set; }
        public Guid? reviewedByModeratorId { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime? resolvedAt { get; set; }
    }
}
