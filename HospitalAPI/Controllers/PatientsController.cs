using HospitalApi.Models.Dtos.Requests;
using HospitalApi.Models.Exceptions;
using HospitalApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(
        IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var result = await _patientService.GetPatientsAsync(search, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed(
        string pesel,
        CreateBedAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _patientService.AssignBedAsync(pesel, request, cancellationToken);
            return Created();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
    
}