using System;

namespace Lawyer.Repository.Entities
{
    public class CaseNote
    {
        public int Id { get; set; }
        public string? CaseId { get; set; }
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
