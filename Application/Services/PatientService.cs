
using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responces;
using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class PatientService(
    IPatientRepository patientRepository,
    IMemoryCache memoryCache) : IPatientService
{
    private IPatientRepository repository = patientRepository;
    private IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<bool>> AddPatientAsync(CreatePatientDto dto)
    {
        if (dto.BirthDate is not DateTime birthDate)
            return ApiResponse<bool>.FailureResponse(
                HttpStatusCode.BadRequest, "Birth date is required.");

        var patient = new Patient()
        {
            Fullname = dto.Fullname,
            Phone = dto.Phone,
            BirthDate = birthDate
        };

        var res = await repository.AddPatientAsync(patient);

        if (res == true)
            cache.Remove("patients-version");

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> DeactivatePatientAsync(int id)
    {
        var res = await repository.DeactivatePatientAsync(id);

        if (res == true)
            cache.Remove("patients-version");

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deactivated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deactivated.", res);
    }

    public async Task<ApiResponse<PatientDto>> GetPatientAsync(int id)
    {
        var patient = await repository.GetPatientAsync(id);
        var res = patient == null ? null : new PatientDto()
        {
            Id = patient.Id,
            Fullname = patient.Fullname,
            Phone = patient.Phone,
            BirthDate = patient.BirthDate,
            IsActive = patient.IsActive,
            CreatedAt = patient.CreateAt
        };

        return res != null
        ? new ApiResponse<PatientDto>(HttpStatusCode.OK, "Patient with given id.", res)
        : new ApiResponse<PatientDto>(HttpStatusCode.NotFound, "No patient with given id.");
    }

    public async Task<PagedResponse<PatientDto>> GetPatientsAsync(PatientFilter filter)
    {
        var version = cache.GetOrCreate("patients-version", entry => Guid.NewGuid());
        var cacheKey = $"patients:{version}:{filter.PageNumber}:{filter.PageSize}:{filter.Fullname}:{filter.Phone}:{filter.IsActive}";

        return (await cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var patients = await repository.GetPatientsAsync(filter);
            var items = patients.Items.Select(x => new PatientDto()
            {
                Id = x.Id,
                Fullname = x.Fullname,
                Phone = x.Phone,
                BirthDate = x.BirthDate,
                IsActive = x.IsActive,
                CreatedAt = x.CreateAt
            }).ToList();

            return new PagedResponse<PatientDto>(
                items,
                patients.TotalCount,
                patients.PageNumber,
                patients.PageSize,
                "List of patients.");
        }))!;
    }

    public async Task<ApiResponse<bool>> UpdatePatientAsync(int id, UpdatePatientDto dto)
    {
        if (dto.BirthDate is not DateTime birthDate)
            return ApiResponse<bool>.FailureResponse(
                HttpStatusCode.BadRequest, "Birth date is required.");

        var patient = new Patient()
        {
            Id = id,
            Fullname = dto.Fullname,
            Phone = dto.Phone,
            BirthDate = birthDate,
            IsActive = dto.IsActive
        };

        var res = await repository.UpdatePatientAsync(patient);

        if (res == true)
            cache.Remove("patients-version");

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }
}
