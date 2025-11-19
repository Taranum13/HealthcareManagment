using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthcareManagement.Entities
{
    public class Patient : Entity<int>
    {
        [Required]
        [StringLength(100)]
        public string PatientName { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        [StringLength(20)]
        public string Gender { get; set; }

        public int BedId { get; set; }

        [ForeignKey(nameof(BedId))]
        public Bed Bed { get; set; }

        public bool IsDischarged { get; set; }
    }
}
