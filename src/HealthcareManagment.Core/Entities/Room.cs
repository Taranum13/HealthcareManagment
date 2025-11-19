using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace HealthcareManagement.Entities
{
    public class Room : Entity<int>
    {
        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }
    }
}
