using System.ComponentModel.DataAnnotations;

namespace POE2.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public string LecturerName { get; set; } = "";

        [Range(1, 1000)]
        public int HoursWorked { get; set; }

        [Range(50, 2000)]
        public decimal HourlyRate { get; set; }

        public string Notes { get; set; } = "";

        // Optional file upload path
        public string Filepath { get; set; } = "";

        // Claim status (Pending, Approved, Rejected)
        public string Status { get; set; } = "Pending";
    }
}
