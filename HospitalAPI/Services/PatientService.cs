using HospitalAPI.Data;
using HospitalAPI.Models;
using HospitalApi.Models.Dtos.Requests;
using HospitalApi.Models.Dtos.Responses;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Services;

public class PatientService : IPatientService
{
    private readonly ApbdContext _context;

    public PatientService(ApbdContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDto>> GetPatientsAsync(
        string? search,
        CancellationToken cancellationToken)
    {
        IQueryable<Patient> query = _context.Patients
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, $"%{search}%")
                ||
                EF.Functions.Like(p.LastName, $"%{search}%"));
        }

        return await query
            .Select(p => new PatientDto
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female",

                Admissions = p.Admissions
                    .Select(a => new AdmissionDto
                    {
                        Id = a.Id,
                        AdmissionDate = a.AdmissionDate,
                        DischargeDate = a.DischargeDate,

                        Ward = new WardDto
                        {
                            Id = a.Ward.Id,
                            Name = a.Ward.Name,
                            Description = a.Ward.Description
                        }
                    }).ToList(),

                BedAssignments = p.BedAssignments
                    .Select(ba => new BedAssignmentDto
                    {
                        Id = ba.Id,
                        From = ba.From,
                        To = ba.To,

                        Bed = new BedDto
                        {
                            Id = ba.Bed.Id,

                            BedType = new BedTypeDto
                            {
                                Id = ba.Bed.BedType.Id,
                                Name = ba.Bed.BedType.Name,
                                Description =
                                    ba.Bed.BedType.Description
                            },

                            Room = new RoomDto
                            {
                                Id = ba.Bed.Room.Id,
                                HasTv = ba.Bed.Room.HasTv,

                                Ward = new WardDto
                                {
                                    Id = ba.Bed.Room.Ward.Id,
                                    Name = ba.Bed.Room.Ward.Name,
                                    Description =
                                        ba.Bed.Room.Ward.Description
                                }
                            }
                        }
                    }).ToList()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task AssignBedAsync(
        string pesel,
        CreateBedAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        var patientExists = await _context.Patients.AnyAsync(p => p.Pesel == pesel, cancellationToken);
        if (!patientExists)
        {
            throw new KeyNotFoundException($"Pacjent o podanym numerze PESEL '{pesel}' nie istnieje.");
        }

        var wardExists = await _context.Wards.AnyAsync(w => w.Name == request.Ward, cancellationToken);
        if (!wardExists)
        {
            throw new KeyNotFoundException($"Oddział o nazwie '{request.Ward}' nie istnieje.");
        }

        var bedTypeExists = await _context.BedTypes.AnyAsync(bt => bt.Name == request.BedType, cancellationToken);
        if (!bedTypeExists)
        {
            throw new KeyNotFoundException($"Typ łóżka '{request.BedType}' nie istnieje.");
        }

        var reqFrom = request.From;
        var reqTo = request.To;

        var availableBed = await _context.Beds
            .Where(b => b.Room.Ward.Name == request.Ward && b.BedType.Name == request.BedType)
            .Where(b => !_context.BedAssignments
                .Where(ba => ba.BedId == b.Id)
                .Any(ba =>
                    (reqTo == null || ba.From < reqTo.Value) && (ba.To == null || ba.To.Value > reqFrom)
                )
            )
            .FirstOrDefaultAsync(cancellationToken);

        if (availableBed == null)
        {
            throw new KeyNotFoundException(
                $"Brak wolnego łóżka typu '{request.BedType}' na oddziale '{request.Ward}' w wybranym przedziale czasowym.");
        }

        var newAssignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = reqFrom,
            To = reqTo
        };

        await _context.BedAssignments.AddAsync(newAssignment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
    
}