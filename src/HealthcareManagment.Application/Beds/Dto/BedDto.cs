namespace HealthcareManagment.Beds.Dto
{
    public class BedDto
    {
        public int Id { get; set; }
        public string BedNumber { get; set; }
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public bool IsOccupied { get; set; }
    }
}
