using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthcareManagement.Entities
{
    public class PatientDoctor : Entity<int>
    {
        [ForeignKey("Patient")]
        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
    }
}
