using System.Collections.Generic;

public class CreatePatientDto
{
    public string PatientName { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public List<int> DoctorIds { get; set; } = new List<int>();

    public int BedId { get; set; }
}
