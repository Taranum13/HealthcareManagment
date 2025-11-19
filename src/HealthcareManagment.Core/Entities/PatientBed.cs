using Abp.Domain.Entities;
using HealthcareManagement.Entities;
using System;

namespace HealthcareManagement.Entities
{
    public class PatientBed : Entity<int>
    {
        public int PatientId { get; set; }
        public int BedId { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReleasedAt { get; set; }
        public bool IsActive { get; set; } = true;

        public Patient Patient { get; set; }
        public Bed Bed { get; set; }
    }
}
