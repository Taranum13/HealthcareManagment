using System.Collections.Generic;

public class UpdatePatientDto
{
    public int Id { get; set; }
    public string PatientName { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public List<int> DoctorIds { get; set; } = new List<int>();

    public int BedId { get; set; }
    public bool IsDischarged { get; set; }
}
