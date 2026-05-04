using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elderly_System.DAL.DTO.Response.Doctor
{
    public class DoctorDetailsDto
    {
        public string Id { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? City { get; set; }
        public string MedicalRank { get; set; } = null!;
        public List<string> Specializations { get; set; } = new();
        public List<string> CurrentWorkPlaces { get; set; } = new();
    }
}
