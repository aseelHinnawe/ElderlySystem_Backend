using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elderly_System.DAL.DTO.Response.Doctor
{
    public class DoctorMatchingDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public List<string> Specializations { get; set; } = new();
        public string MedicalRank { get; set; } = string.Empty;
        public string YearsOfExperience { get; set; } = string.Empty;
    }
}
