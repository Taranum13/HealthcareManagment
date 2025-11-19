using System.ComponentModel.DataAnnotations;

namespace HealthcareManagment.Beds.Dto
{
    public class UpdateBedDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string BedNumber { get; set; }

        public bool IsOccupied { get; set; }

        [Required]
        public int RoomId { get; set; }
    }
}
