using ElderlySystem.DAL.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elderly_System.DAL.Model
{
    public class Doctor : ApplicationUser
    {
        public string MedicalRank { get; set; } = null!;
        public string YearsOfExperience { get; set; } = null!;
        public DateTime BDate { get; set; }
        public ICollection<DoctorSpecialization> Specializations { get; set; } = new List<DoctorSpecialization>();
        public ICollection<DoctorDisease> Diseases { get; set; } = new List<DoctorDisease>();

        public ICollection<DoctorWorkPlace> WorkPlaces { get; set; } = new List<DoctorWorkPlace>();

       
        public ICollection<DoctorUniversity> Universities { get; set; } = new List<DoctorUniversity>();


        public ICollection<MedicalReport> MedicalReports { get; set; } = new List<MedicalReport>();
        public ICollection<Elderly> Elderlies { get; set; } = new List<Elderly>();

        [NotMapped]
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - BDate.Year;
                if (BDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}
