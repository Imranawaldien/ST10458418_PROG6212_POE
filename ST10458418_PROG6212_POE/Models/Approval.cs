using System;
using System.ComponentModel.DataAnnotations;

namespace ST10458418_PROG6212_POE.Models
{
    public class Approval
    {
        [Key]
        public int ApprovalId { get; set; }

        public int ClaimId { get; set; }
        public Claim Claim { get; set; }

        public int ReviewerId { get; set; }
        public string ReviewerEmail { get; set; }

        public string Action { get; set; } // APPROVED / REJECTED
        public string Comments { get; set; }
        public DateTime ActionAt { get; set; } = DateTime.UtcNow;
    }
}
