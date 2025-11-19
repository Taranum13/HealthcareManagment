using Abp.Application.Services.Dto;
using System.Collections.Generic;

public class PatientListDto : EntityDto<int>
{
    public string PatientName { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public List<int> DoctorIds { get; set; } = new();
    public List<string> DoctorNames { get; set; } = new();

    public int BedId { get; set; }
    public string BedNumber { get; set; }

    public int RoomId { get; set; }
    public string RoomNumber { get; set; }

    public bool IsDischarged { get; set; }
}
