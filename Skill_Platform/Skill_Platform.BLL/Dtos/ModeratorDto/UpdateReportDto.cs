using Skill_Platform.DAL.Model.Moderator;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Skill_Platform.BLL.Dtos.ModeratorDto
{
    public class UpdateReportDto
    {
        //Open, Reviewing, Resolved, Dismissed
        [Required(ErrorMessage = "Status is required")]
        [EnumDataType(typeof(ReportStatus), ErrorMessage = "Invalid status")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ReportStatus? status { get; set; }
    }
}
