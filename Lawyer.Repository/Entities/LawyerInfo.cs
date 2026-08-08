using System;

namespace Lawyer.Repository.Entities
{
    public class LawyerInfo
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Biography { get; set; }
        public string? Description { get; set; }
        public decimal Rating { get; set; }
        public int Reviews { get; set; }
        public string? ProfilePhoto { get; set; }
        public string? Status { get; set; }
        public string? Experience { get; set; }
        public int? Total_Cases { get; set; }
        public string? Win_Rate { get; set; }
        public int? Active_Cases { get; set; }
        public string? Expertise { get; set; }
        public string? Office_hours { get; set; }
        public int? UserId { get; set; }

        public bool IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
