namespace HospitalApi.Models.Dtos.Requests;

using System.ComponentModel.DataAnnotations;

public class CreateBedAssignmentRequest
{
    [Required(ErrorMessage = "Data rozpoczęcia jest wymagana.")]
    public DateTime From { get; set; }

    public DateTime? To { get; set; }

    [Required(ErrorMessage = "Typ łóżka jest wymagany.")]
    [MaxLength(300)]
    public string BedType { get; set; } = null!;

    [Required(ErrorMessage = "Oddział jest wymagany.")]
    [MaxLength(300)]
    public string Ward { get; set; } = null!;
}