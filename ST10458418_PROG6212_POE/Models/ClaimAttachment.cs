using System.ComponentModel.DataAnnotations;

namespace ST10458418_PROG6212_POE.Models
{
    public class ClaimAttachment
    {
        [Key]
        public int AttachmentId { get; set; }

        public int ClaimId { get; set; }
        public Claim Claim { get; set; }

        public string FileName { get; set; }
        public string OriginalFileName { get; set; }
    }
}
