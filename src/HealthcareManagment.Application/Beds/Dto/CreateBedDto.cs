using System.ComponentModel.DataAnnotations;

namespace HealthcareManagment.Beds.Dto
{
    public class CreateBedDto
    {
        [Required]
        [StringLength(20)]
        public string BedNumber { get; set; }

        [Required]
        public int RoomId { get; set; }
        public bool IsOccupied { get; set; } = false;
    }
}
