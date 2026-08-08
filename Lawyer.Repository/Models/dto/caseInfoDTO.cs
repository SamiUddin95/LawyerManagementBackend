using System;
using Lawyer.Repository.Enums;

namespace Lawyer.Web.Models.dto
{
    public class caseInfoDTO
    {
        public int Id { get; set; }
        public string? CaseId { get; set; }
        public CaseType CaseType { get; set; }
        public DateTime? Date { get; set; }
        public int? UserId { get; set; }
        public int? LawyerId { get; set; }
        public SubmissionMethod SubmissionMethod { get; set; }
        public string? File_Location { get; set; }
        public string? File_Path { get; set; }
        public AppointmentType Appointment_Type { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public CaseStatus Status { get; set; }
        public string? CaseNumber { get; set; }
        public string? Court { get; set; }
        public string? ScheduleStatus { get; set; }
        public DateTime? NextHearing { get; set; }
        public string? Under_Section { get; set; }
        public string? Advocate { get; set; }
        public string? Advocate2 { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

    public class caseInfoListDTO
    {
        public int Id { get; set; }
        public string? CaseId { get; set; }
        public DateTime? Date { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public int? LawyerId { get; set; }
        public string? LawyerName { get; set; }
        public string? CaseNumber { get; set; }
        public string? CourtName { get; set; }
        public string? ScheduleStatus { get; set; }
        public string? Under_Section { get; set; }
        public string? Advocate { get; set; }
        public string? Advocate2 { get; set; }
        public CaseStatus Status { get; set; }
        public DateTime? HearingDate { get; set; }
        public string? Action { get; set; }
    }

    public class caseInfoUpdateDTO
    {
        public int? LawyerId { get; set; }
        public string? CaseNumber { get; set; }
        public string? Court { get; set; }
        public DateTime? NextHearing { get; set; }
        public string? ScheduleStatus { get; set; }
        public string? Under_Section { get; set; }
        public string? Advocate { get; set; }
        public string? Advocate2 { get; set; }
        public CaseStatus Status { get; set; }
    }
}
