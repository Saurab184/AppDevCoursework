namespace AppDevCoursework.Models;

public sealed class StudentRecord
{
    public string StudentId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    // Student enrollment status
    public bool IsActive { get; set; } = true;

    // Academic organization fields
    public string Programme { get; set; } = "BSc Computing";
    public string Semester { get; set; } = "Semester 1";
    public string ClassName { get; set; } = "L4C1";

    // Course / Assessment records
    public List<SubjectAssessment> Assessments { get; set; } = [];

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public string FullName => $"{FirstName} {LastName}".Trim();

    public string Initials
    {
        get
        {
            var first = string.IsNullOrWhiteSpace(FirstName) ? "" : FirstName.Trim()[0].ToString().ToUpperInvariant();
            var last = string.IsNullOrWhiteSpace(LastName) ? "" : LastName.Trim()[0].ToString().ToUpperInvariant();
            var combined = $"{first}{last}";
            return string.IsNullOrEmpty(combined) ? "?" : combined;
        }
    }

    public StudentRecord Clone() => new()
    {
        StudentId = StudentId,
        FirstName = FirstName,
        LastName = LastName,
        Email = Email,
        PhoneNumber = PhoneNumber,
        IsActive = IsActive,
        Programme = Programme,
        Semester = Semester,
        ClassName = ClassName,
        UpdatedAt = UpdatedAt,
        Assessments = Assessments.Select(a => a.Clone()).ToList()
    };
}
