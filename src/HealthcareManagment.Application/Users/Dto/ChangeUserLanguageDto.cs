using System.ComponentModel.DataAnnotations;

namespace HealthcareManagment.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}