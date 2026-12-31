namespace AppDevCoursework.Models;

public sealed record GradeBand(string Grade, double MinPercentage, double GradePoint, bool IsPass);

public sealed record GradeSummary(
    double TotalMarks,
    double MaxTotalMarks,
    double Percentage,
    string Grade,
    double GradePoint,
    bool IsPass)
{
    public string StatusLabel => IsPass ? "Pass" : "Support Needed";
}
