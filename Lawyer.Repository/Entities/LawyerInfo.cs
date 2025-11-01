using System;

namespace Lawyer.Repository.Entities
{
    public class LawyerInfo
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Category { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Biography { get; set; }
        public string? Description { get; set; }
        public decimal Rating { get; set; }
        public int Reviews { get; set; }
        public string? ProfilePhoto { get; set; }

        public bool IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
