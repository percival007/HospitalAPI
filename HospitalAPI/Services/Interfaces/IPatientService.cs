using HospitalApi.Models.Dtos.Requests;
using HospitalApi.Models.Dtos.Responses;

namespace HospitalApi.Services.Interfaces;

public interface IPatientService
{
    Task<List<PatientDto>> GetPatientsAsync(
        string? search,
        CancellationToken cancellationToken);

    Task AssignBedAsync(
        string pesel,
        CreateBedAssignmentRequest request,
        CancellationToken cancellationToken);
}