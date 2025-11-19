using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace HealthcareManagement.Patients.Dto
{
    public class PatientDto : EntityDto<int>
    {
        public string PatientName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }

        // Display fields
        public List<string> DoctorNames { get; set; } = new List<string>();
        public string BedNumber { get; set; }
        public string RoomNumber { get; set; }
    }
}
