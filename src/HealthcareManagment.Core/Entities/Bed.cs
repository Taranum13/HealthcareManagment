using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthcareManagement.Entities
{
    public class Bed : Entity<int>
    {
        [Required]
        [StringLength(20)]
        public string BedNumber { get; set; }
        public int RoomId { get; set; }

    [ForeignKey(nameof(RoomId))]
    public Room Room { get; set; }
        public bool IsOccupied { get; set; }
    }
}
