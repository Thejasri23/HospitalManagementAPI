namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string Disease { get; set; } = string.Empty;

        // Foreign key
        public int DoctorId { get; set; }

        // Navigation property (Many Patients → 1 Doctor)
        public Doctor Doctor { get; set; }
    }
}