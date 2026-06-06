namespace HospitalApi.Models.Dtos.Responses;

public class BedAssignmentDto
{
    public int Id { get; set; }

    public DateTime From { get; set; }

    public DateTime? To { get; set; }

    public BedDto Bed { get; set; } = null!;
}