using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


namespace LaborReport.Models
{
    [Owned]
    public class Address
    {
        [MaxLength(200)]
        public string? AddressLine1 { get; set; } 

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(20)]
        public string? PostalCode { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }
    }
}
