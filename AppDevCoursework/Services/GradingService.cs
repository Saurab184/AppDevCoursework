using AppDevCoursework.Models;

namespace AppDevCoursework.Services;

public sealed class GradingService
{
    public GradeBand[] Bands { get; } =
    [
        new GradeBand("A+", 90, 4.0, true),
        new GradeBand("A", 80, 3.7, true),
        new GradeBand("B+", 70, 3.3, true),
        new GradeBand("B", 60, 3.0, true),
        new GradeBand("C+", 50, 2.5, true),
        new GradeBand("C", 40, 2.0, true),
        new GradeBand("F", 0, 0.0, false)
    ];

    public GradeSummary CalculateAssessment(SubjectAssessment assessment)
    {
        var cwRatio = assessment.CourseworkMax > 0 ? Math.Clamp(assessment.Coursework / assessment.CourseworkMax, 0, 1) : 0;
        var prRatio = assessment.PracticalExamMax > 0 ? Math.Clamp(assessment.PracticalExam / assessment.PracticalExamMax, 0, 1) : 0;
        var gcRatio = assessment.GroupCourseworkMax > 0 ? Math.Clamp(assessment.GroupCoursework / assessment.GroupCourseworkMax, 0, 1) : 0;
        var ueRatio = assessment.UnseenExamMax > 0 ? Math.Clamp(assessment.UnseenExam / assessment.UnseenExamMax, 0, 1) : 0;

        var totalWeight = assessment.CourseworkWeight + assessment.PracticalExamWeight +
                          assessment.GroupCourseworkWeight + assessment.UnseenExamWeight;

        double percentage;
        if (totalWeight > 0)
        {
            percentage = (
                cwRatio * assessment.CourseworkWeight +
                prRatio * assessment.PracticalExamWeight +
                gcRatio * assessment.GroupCourseworkWeight +
                ueRatio * assessment.UnseenExamWeight
            ) / totalWeight * 100.0;
        }
        else
        {
            percentage = 0;
        }

        var rawTotal = assessment.Coursework + assessment.PracticalExam +
                       assessment.GroupCoursework + assessment.UnseenExam;
        var rawMax = assessment.CourseworkMax + assessment.PracticalExamMax +
                     assessment.GroupCourseworkMax + assessment.UnseenExamMax;

        return BuildSummary(rawTotal, rawMax, percentage);
    }

    public GradeSummary CalculateStudentOverall(StudentRecord student)
    {
        if (student.Assessments.Count == 0)
        {
            return new GradeSummary(0, 0, 0, "—", 0.0, false);
        }

        var summaries = student.Assessments.Select(CalculateAssessment).ToList();
        var avgPercentage = summaries.Average(s => s.Percentage);
        var totalMarks = summaries.Sum(s => s.TotalMarks);
        var maxTotalMarks = summaries.Sum(s => s.MaxTotalMarks);

        return BuildSummary(totalMarks, maxTotalMarks, avgPercentage);
    }

    private GradeSummary BuildSummary(double totalMarks, double maxTotalMarks, double percentage)
    {
        var roundedPct = Math.Round(percentage, 1);
        var band = Bands.FirstOrDefault(b => roundedPct >= b.MinPercentage) ?? Bands[^1];

        return new GradeSummary(
            Math.Round(totalMarks, 1),
            Math.Round(maxTotalMarks, 1),
            roundedPct,
            band.Grade,
            band.GradePoint,
            band.IsPass);
    }
}
