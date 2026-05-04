using Elderly_System.BLL.Service.Interface;
using Elderly_System.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace Elderly_System.BLL.Service.Classes
{
    public class MatchingService : IMatchingService
    {
        private readonly IMatchingRepository _repository;
        private readonly HttpClient _httpClient;

        public MatchingService(IMatchingRepository repository)
    {
        _repository = repository;
        _httpClient = new HttpClient();
        }

        public async Task<string> GetMatchingDataAsync(int elderlyId)
        {
            var elderly = await _repository.GetElderlyForMatchingAsync(elderlyId);
            if (elderly == null)
            {
                return JsonSerializer.Serialize(new
                {
                    success = false,
                    message = "Elderly not found"
                });
            }

            // 2. جلب الدكاترة
            var doctors = await _repository.GetDoctorsForMatchingAsync();
            var elderlyDto = new
            {
                id = elderly.Id,
                fullName = elderly.Name,
                diseases = elderly.Diseases?.ToList() ?? new List<string>(),
                healthStatus = elderly.HealthStatus
            };

            // 4. تحويل الدكاترة
            var doctorsDto = doctors.Select(d => new
            {
                id = d.Id,
                fullName = d.FullName,

                specializations = d.Specializations
                    .Select(s => s.Specialization)
                    .ToList(),             

                yearsOfExperience = int.Parse(d.YearsOfExperience ?? "0"),

                medicalRank = d.MedicalRank
            }).ToList();

            var data = new
            {
                elderly = elderlyDto,
                doctors = doctorsDto
            };

            var aiResult = await SendToAiAsync(data);

            return aiResult;
        }

        private async Task<string> SendToAiAsync(object data)
        {
            var json = JsonSerializer.Serialize(data);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("http://localhost:5000/match", content);

            return await response.Content.ReadAsStringAsync();
        }
    }
}
