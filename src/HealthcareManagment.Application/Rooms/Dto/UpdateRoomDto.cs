using System.ComponentModel.DataAnnotations;

namespace HealthcareManagement.Rooms.Dto
{
    public class UpdateRoomDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string RoomNumber { get; set; }

        [Range(1, 100)]
        public int Capacity { get; set; }
    }
}
