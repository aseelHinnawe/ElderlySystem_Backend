using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elderly_System.DAL.DTO.Response.Elderly
{
    public class ElderlyMatchingDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public List<string> Diseases { get; set; } = new();
        public string HealthStatus { get; set; } = string.Empty;
    }
}
