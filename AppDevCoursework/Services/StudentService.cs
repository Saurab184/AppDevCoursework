using System.Text.Json;
using AppDevCoursework.Models;

namespace AppDevCoursework.Services;

public sealed class StudentService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _storagePath;
    private readonly List<StudentRecord> _students = [];
    private readonly object _sync = new();

    public event Action? StudentsChanged;

    public string[] DefaultProgrammes { get; } =
    [
        "BSc Computing",
        "BSc Networking & Cyber Security",
        "BSc AI & Data Science",
        "BSc Multimedia Technologies"
    ];

    public string[] DefaultSemesters { get; } =
    [
        "Semester 1",
        "Semester 2",
        "Semester 3",
        "Semester 4",
        "Semester 5",
        "Semester 6"
    ];

    public string[] DefaultSubjects { get; } =
    [
        "Application Development",
        "Database Systems",
        "Data Structures & Algorithms",
        "Software Engineering",
        "Computer Networks",
        "Operating Systems"
    ];

    public StudentService()
    {
        _storagePath = Path.Combine(FileSystem.AppDataDirectory, "students.json");
        LoadOrSeed();
    }

    public IReadOnlyList<StudentRecord> GetAll()
    {
        lock (_sync)
        {
            return _students
                .OrderBy(s => s.StudentId, StringComparer.OrdinalIgnoreCase)
                .Select(s => s.Clone())
                .ToList();
        }
    }

    public (bool Success, string? Error) Add(StudentRecord record)
    {
        var validationError = Validate(record, existingStudentId: null);
        if (validationError is not null)
        {
            return (false, validationError);
        }

        lock (_sync)
        {
            var copy = Normalize(record);
            copy.UpdatedAt = DateTime.Now;
            _students.Add(copy);
            SaveInternal();
        }

        StudentsChanged?.Invoke();
        return (true, null);
    }

    public (bool Success, string? Error) Update(string originalStudentId, StudentRecord updated)
    {
        var validationError = Validate(updated, existingStudentId: originalStudentId);
        if (validationError is not null)
        {
            return (false, validationError);
        }

        lock (_sync)
        {
            var index = _students.FindIndex(s =>
                string.Equals(s.StudentId, originalStudentId, StringComparison.OrdinalIgnoreCase));

            if (index < 0)
            {
                return (false, $"Student '{originalStudentId}' was not found.");
            }

            var copy = Normalize(updated);
            copy.UpdatedAt = DateTime.Now;
            _students[index] = copy;
            SaveInternal();
        }

        StudentsChanged?.Invoke();
        return (true, null);
    }

    public bool Delete(string studentId)
    {
        bool removed;
        lock (_sync)
        {
            removed = _students.RemoveAll(s =>
                string.Equals(s.StudentId, studentId, StringComparison.OrdinalIgnoreCase)) > 0;

            if (removed)
            {
                SaveInternal();
            }
        }

        if (removed)
        {
            StudentsChanged?.Invoke();
        }

        return removed;
    }

    private string? Validate(StudentRecord record, string? existingStudentId)
    {
        if (string.IsNullOrWhiteSpace(record.StudentId))
            return "Student ID is required.";

        if (string.IsNullOrWhiteSpace(record.FirstName))
            return "First name is required.";

        if (string.IsNullOrWhiteSpace(record.LastName))
            return "Last name is required.";

        if (!string.IsNullOrWhiteSpace(record.Email) &&
            (!record.Email.Contains('@') || !record.Email.Contains('.')))
        {
            return "Please enter a valid email address.";
        }

        var candidateId = record.StudentId.Trim();
        lock (_sync)
        {
            var duplicateExists = _students.Any(s =>
                string.Equals(s.StudentId, candidateId, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(s.StudentId, existingStudentId, StringComparison.OrdinalIgnoreCase));

            if (duplicateExists)
            {
                return $"A student with ID '{candidateId}' already exists.";
            }
        }

        var seenSubjects = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var assessment in record.Assessments)
        {
            if (string.IsNullOrWhiteSpace(assessment.SubjectName))
                return "Every subject row must have a subject name.";

            var subjectKey = assessment.SubjectName.Trim();
            if (!seenSubjects.Add(subjectKey))
                return $"Duplicate subject '{subjectKey}' found for this student.";

            if (assessment.Coursework < 0 || assessment.Coursework > assessment.CourseworkMax)
                return $"Coursework marks for '{subjectKey}' must be between 0 and {assessment.CourseworkMax}.";

            if (assessment.PracticalExam < 0 || assessment.PracticalExam > assessment.PracticalExamMax)
                return $"Practical exam marks for '{subjectKey}' must be between 0 and {assessment.PracticalExamMax}.";

            if (assessment.GroupCoursework < 0 || assessment.GroupCoursework > assessment.GroupCourseworkMax)
                return $"Group coursework marks for '{subjectKey}' must be between 0 and {assessment.GroupCourseworkMax}.";

            if (assessment.UnseenExam < 0 || assessment.UnseenExam > assessment.UnseenExamMax)
                return $"Unseen exam marks for '{subjectKey}' must be between 0 and {assessment.UnseenExamMax}.";

            var weightSum = assessment.CourseworkWeight + assessment.PracticalExamWeight +
                            assessment.GroupCourseworkWeight + assessment.UnseenExamWeight;

            if (weightSum <= 0)
                return $"Weightings for '{subjectKey}' must be greater than 0.";
        }

        return null;
    }

    private static StudentRecord Normalize(StudentRecord record)
    {
        var copy = record.Clone();
        copy.StudentId = copy.StudentId.Trim();
        copy.FirstName = copy.FirstName.Trim();
        copy.LastName = copy.LastName.Trim();
        copy.Email = copy.Email.Trim();
        copy.PhoneNumber = copy.PhoneNumber.Trim();
        copy.Programme = string.IsNullOrWhiteSpace(copy.Programme) ? "BSc Computing" : copy.Programme.Trim();
        copy.Semester = string.IsNullOrWhiteSpace(copy.Semester) ? "Semester 1" : copy.Semester.Trim();
        copy.ClassName = string.IsNullOrWhiteSpace(copy.ClassName) ? "L4C1" : copy.ClassName.Trim();

        foreach (var assessment in copy.Assessments)
        {
            assessment.SubjectName = assessment.SubjectName.Trim();
        }

        return copy;
    }

    private void LoadOrSeed()
    {
        lock (_sync)
        {
            try
            {
                if (File.Exists(_storagePath))
                {
                    var json = File.ReadAllText(_storagePath);
                    var loaded = JsonSerializer.Deserialize<List<StudentRecord>>(json, JsonOptions);
                    if (loaded is not null)
                    {
                        _students.Clear();
                        _students.AddRange(loaded);
                        return;
                    }
                }
            }
            catch
            {
                // Fall back to sample seed if storage file is unreadable.
            }

            _students.Clear();
            _students.AddRange(CreateSeedStudents());
            SaveInternal();
        }
    }

    private void SaveInternal()
    {
        try
        {
            var dir = Path.GetDirectoryName(_storagePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var json = JsonSerializer.Serialize(_students, JsonOptions);
            File.WriteAllText(_storagePath, json);
        }
        catch
        {
            // Keep in-memory state active if disk write fails.
        }
    }

    private static List<StudentRecord> CreateSeedStudents() =>
    [
        new StudentRecord
        {
            StudentId = "NP01CP4A260001",
            FirstName = "Aarav",
            LastName = "Shrestha",
            Email = "aarav.shrestha@islington.edu.np",
            PhoneNumber = "+977 9841001122",
            Programme = "BSc Computing",
            Semester = "Semester 4",
            ClassName = "L5C1",
            Assessments =
            [
                new SubjectAssessment
                {
                    SubjectName = "Application Development",
                    Coursework = 86,
                    PracticalExam = 82,
                    GroupCoursework = 88,
                    UnseenExam = 79
                },
                new SubjectAssessment
                {
                    SubjectName = "Database Systems",
                    Coursework = 78,
                    PracticalExam = 84,
                    GroupCoursework = 80,
                    UnseenExam = 76
                }
            ]
        },
        new StudentRecord
        {
            StudentId = "NP01CP4A260002",
            FirstName = "Diya",
            LastName = "Gurung",
            Email = "diya.gurung@islington.edu.np",
            PhoneNumber = "+977 9803112244",
            Programme = "BSc AI & Data Science",
            Semester = "Semester 2",
            ClassName = "L4C2",
            Assessments =
            [
                new SubjectAssessment
                {
                    SubjectName = "Data Structures & Algorithms",
                    Coursework = 92,
                    PracticalExam = 95,
                    GroupCoursework = 89,
                    UnseenExam = 90
                }
            ]
        },
        new StudentRecord
        {
            StudentId = "NP01CP4A260003",
            FirstName = "Rohan",
            LastName = "Thapa",
            Email = "rohan.thapa@islington.edu.np",
            PhoneNumber = "+977 9818223344",
            Programme = "BSc Networking & Cyber Security",
            Semester = "Semester 3",
            ClassName = "L5N1",
            Assessments =
            [
                new SubjectAssessment
                {
                    SubjectName = "Computer Networks",
                    Coursework = 62,
                    PracticalExam = 68,
                    GroupCoursework = 70,
                    UnseenExam = 58
                }
            ]
        },
        new StudentRecord
        {
            StudentId = "NP01CP4A260004",
            FirstName = "Sana",
            LastName = "Karki",
            Email = "sana.karki@islington.edu.np",
            PhoneNumber = "+977 9860334455",
            Programme = "BSc Computing",
            Semester = "Semester 1",
            ClassName = "L4C1",
            Assessments =
            [
                new SubjectAssessment
                {
                    SubjectName = "Software Engineering",
                    Coursework = 36,
                    PracticalExam = 38,
                    GroupCoursework = 42,
                    UnseenExam = 32
                }
            ]
        }
    ];
}
