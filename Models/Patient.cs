using LaborReport.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace LaborReport.Models
{
    [Index(nameof(PatientIdentifier), IsUnique = true)]
   public class Patient
    {
        [Required]
        [MaxLength(50)]
        public string PatientIdentifier { get; set; } 

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [MaxLength(200)]
        public string ReferringDoctor { get; set; } 

        public DateTime DateOfBirth { get; set; }

        public GenderType Gender { get; set; }

        [MaxLength(100)]
        [EmailAddress] 
        public string? Email { get; set; }

        [MaxLength(30)]
        public string? PhoneNumber { get; set; }

        public Address PatientAddress { get; set; } = new Address();

        public string? Notes { get; set; }

        [NotMapped]
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }


    }
}
