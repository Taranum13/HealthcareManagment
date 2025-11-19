using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities;

namespace HealthcareManagement.Entities
{
    public class Doctor : Entity<int>
    {
        [Required]
        [StringLength(100)]
        public string DoctorName { get; set; }

        [StringLength(100)]
        public string Speciality { get; set; }
    }
}
