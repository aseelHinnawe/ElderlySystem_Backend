using Elderly_System.DAL.Model;
using ElderlySystem.DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elderly_System.DAL.Repositories.Interfaces
{
    public interface IMatchingRepository
    {
        Task<Elderly> GetElderlyForMatchingAsync(int elderlyId);
        Task<List<Doctor>> GetDoctorsForMatchingAsync();
    }
}
