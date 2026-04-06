namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public string Gender { get; set; } = string.Empty;

        public int Age { get; set; }

        public int ExperienceYears { get; set; }

        public int YearsInHospital { get; set; }

        public string Specialization { get; set; } = string.Empty;

        // Navigation property (1 Doctor → Many Patients)
        public List<Patient> Patients { get; set; } = new List<Patient>();
    }
}