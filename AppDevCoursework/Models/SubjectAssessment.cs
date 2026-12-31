namespace AppDevCoursework.Models;

public sealed class SubjectAssessment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string SubjectName { get; set; } = string.Empty;

    // Assessment components matching the scenario
    public double Coursework { get; set; }
    public double PracticalExam { get; set; }
    public double GroupCoursework { get; set; }
    public double UnseenExam { get; set; }

    // Configurable maximum marks per component
    public double CourseworkMax { get; set; } = 100;
    public double PracticalExamMax { get; set; } = 100;
    public double GroupCourseworkMax { get; set; } = 100;
    public double UnseenExamMax { get; set; } = 100;

    // Configurable component weightings (sum = 100)
    public double CourseworkWeight { get; set; } = 30;
    public double PracticalExamWeight { get; set; } = 20;
    public double GroupCourseworkWeight { get; set; } = 20;
    public double UnseenExamWeight { get; set; } = 30;

    public SubjectAssessment Clone() => new()
    {
        Id = Id,
        SubjectName = SubjectName,
        Coursework = Coursework,
        PracticalExam = PracticalExam,
        GroupCoursework = GroupCoursework,
        UnseenExam = UnseenExam,
        CourseworkMax = CourseworkMax,
        PracticalExamMax = PracticalExamMax,
        GroupCourseworkMax = GroupCourseworkMax,
        UnseenExamMax = UnseenExamMax,
        CourseworkWeight = CourseworkWeight,
        PracticalExamWeight = PracticalExamWeight,
        GroupCourseworkWeight = GroupCourseworkWeight,
        UnseenExamWeight = UnseenExamWeight
    };
}
