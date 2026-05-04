using Elderly_System.DAL.DTO.Request.Elderly;
using Elderly_System.DAL.DTO.Response.Doctor;
using ElderlySystem.BLL.Helpers;
using ElderlySystem.DAL.Model;

namespace Elderly_System.BLL.Service.Interface
{
    public interface IElderlySponsorService
    {
        Task<ServiceResult> GetMyElderliesAsync(string sponsorId);
        Task<ServiceResult> GetElderlyDetailsForSponsorAsync(string sponsorId);
        Task<ServiceResult> GetMedicalReportDiagnosisAsync(int reportId);
        Task<ServiceResult> GetMyElderliesMedicinesAsync(string sponsorId);
        Task<ServiceResult> GetMyElderliesTodayChecklistsAsync(string sponsorId);
        Task<ServiceResult> GetCurrentDoctorAsync(string sponsorId);
        Task<ServiceResult> GetAvailableDoctorsAsync(string sponsorId);
        Task<ServiceResult> CreateDoctorChangeRequestAsync(string sponsorId, CreateDoctorChangeRequestDto dto);
        Task<int?> GetElderlyIdForSponsorAsync(string sponsorId);
        Task<DoctorDetailsDto?> GetDoctorDetailsAsync(string doctorId);
    }
}

