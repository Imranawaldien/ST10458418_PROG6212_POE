using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ST10458418_PROG6212_POE.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        public int LecturerId { get; set; }
        public Lecturer Lecturer { get; set; }

        // Represents the month (we'll store as 1st day of month)
        public DateTime ClaimMonth { get; set; }

        public decimal Hours { get; set; }

        public string ContractCode { get; set; }

        public string Notes { get; set; }

        public string Status { get; set; } = "PENDING";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<ClaimAttachment> Attachments { get; set; } = new();
    }
}
