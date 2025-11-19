using System.ComponentModel.DataAnnotations;

namespace HealthcareManagment.Doctors.Dto
{
    public class UpdateDoctorDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Specialization { get; set; }
    }
}
