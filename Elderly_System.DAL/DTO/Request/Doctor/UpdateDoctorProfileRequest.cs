namespace Elderly_System.DAL.DTO.Request.Doctor
{
    public class UpdateDoctorProfileRequest
    {
        public string? MedicalRank { get; set; }
        public string? YearsOfExperience { get; set; }

        public List<string>? Specializations { get; set; }
        public List<string>? Diseases { get; set; }
        public List<string>? WorkPlaces { get; set; }
    }
}
