using System;
using System.ComponentModel.DataAnnotations;

namespace LegacyMvcApp.Models
{
    /// <summary>
    /// Simple domain model representing a patient record.
    /// This is just for context - the focus of this example is on configuration patterns.
    /// </summary>
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NhsNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(20)]
        public string PostCode { get; set; }

        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        public DateTime RecordCreated { get; set; }

        public DateTime? RecordModified { get; set; }
    }
}
