namespace UniCore.Domain.Students;

public sealed class Student
{
    public Guid Id { get; private set; }

    public string StudentNumber { get; private set; } = string.Empty;

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    public string? BanglaName { get; private set; }
    public string? Gender { get; private set; }
    public string? BloodGroup { get; private set; }
    public string? Nationality { get; private set; }
    public string? AdmissionNumber { get; private set; }
    public string? RegistrationNumber { get; private set; }
    public string? RollNumber { get; private set; }
    public string? Phone { get; private set; }
    public string? AlternativePhone { get; private set; }
    public string? PersonalEmail { get; private set; }
    public string? InstitutionalEmail { get; private set; }
    public string? PresentAddress { get; private set; }
    public string? PermanentAddress { get; private set; }
    public string? FatherName { get; private set; }
    public string? FatherOccupation { get; private set; }
    public string? FatherPhone { get; private set; }
    public string? MotherName { get; private set; }
    public string? MotherOccupation { get; private set; }
    public string? MotherPhone { get; private set; }
    public string? GuardianName { get; private set; }
    public string? GuardianRelationship { get; private set; }
    public string? GuardianPhone { get; private set; }
    public string? GuardianAddress { get; private set; }
    public string? Faculty { get; private set; }
    public string? Department { get; private set; }
    public string? Program { get; private set; }
    public string? AcademicSession { get; private set; }
    public string? Batch { get; private set; }
    public string? Semester { get; private set; }
    public string? Section { get; private set; }
    public string? AdmissionType { get; private set; }
    public string? StudyShift { get; private set; }
    public string? Remarks { get; private set; }

    public DateOnly? DateOfBirth { get; private set; }

    public DateOnly? AdmissionDate { get; private set; }

    public string Status { get; private set; } = "Active";

    public DateTimeOffset? CreatedAtUtc { get; private set; }

    public DateTimeOffset? UpdatedAtUtc { get; private set; }
    private Student()
    {
        // Reserved for ORM materialization.
    }

    private Student(
        string studentNumber,
        string firstName,
        string lastName)
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTimeOffset.UtcNow;

        StudentNumber = NormalizeRequired(
            studentNumber,
            nameof(studentNumber),
            50);

        FirstName = NormalizeRequired(
            firstName,
            nameof(firstName),
            100);

        LastName = NormalizeRequired(
            lastName,
            nameof(lastName),
            100);
    }

    public static Student Create(
        string studentNumber,
        string firstName,
        string lastName)
    {
        return new Student(
            studentNumber,
            firstName,
            lastName);
    }

    public void Update(
        string studentNumber,
        string firstName,
        string lastName)
    {
        var number = NormalizeRequired(
            studentNumber, nameof(studentNumber), 50);

        var first = NormalizeRequired(
            firstName, nameof(firstName), 100);

        var last = NormalizeRequired(
            lastName, nameof(lastName), 100);

        StudentNumber = number;
        FirstName = first;
        LastName = last;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void UpdateProfile(StudentProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        var valueBanglaName = NormalizeOptional(profile.BanglaName, nameof(profile.BanglaName), 200);
        var valueGender = NormalizeOptional(profile.Gender, nameof(profile.Gender), 30);
        var valueBloodGroup = NormalizeOptional(profile.BloodGroup, nameof(profile.BloodGroup), 10);
        var valueNationality = NormalizeOptional(profile.Nationality, nameof(profile.Nationality), 80);
        var valueAdmissionNumber = NormalizeOptional(profile.AdmissionNumber, nameof(profile.AdmissionNumber), 50);
        var valueRegistrationNumber = NormalizeOptional(profile.RegistrationNumber, nameof(profile.RegistrationNumber), 50);
        var valueRollNumber = NormalizeOptional(profile.RollNumber, nameof(profile.RollNumber), 50);
        var valuePhone = NormalizeOptional(profile.Phone, nameof(profile.Phone), 30);
        var valueAlternativePhone = NormalizeOptional(profile.AlternativePhone, nameof(profile.AlternativePhone), 30);
        var valuePersonalEmail = NormalizeOptional(profile.PersonalEmail, nameof(profile.PersonalEmail), 254);
        var valueInstitutionalEmail = NormalizeOptional(profile.InstitutionalEmail, nameof(profile.InstitutionalEmail), 254);
        var valuePresentAddress = NormalizeOptional(profile.PresentAddress, nameof(profile.PresentAddress), 500);
        var valuePermanentAddress = NormalizeOptional(profile.PermanentAddress, nameof(profile.PermanentAddress), 500);
        var valueFatherName = NormalizeOptional(profile.FatherName, nameof(profile.FatherName), 200);
        var valueFatherOccupation = NormalizeOptional(profile.FatherOccupation, nameof(profile.FatherOccupation), 100);
        var valueFatherPhone = NormalizeOptional(profile.FatherPhone, nameof(profile.FatherPhone), 30);
        var valueMotherName = NormalizeOptional(profile.MotherName, nameof(profile.MotherName), 200);
        var valueMotherOccupation = NormalizeOptional(profile.MotherOccupation, nameof(profile.MotherOccupation), 100);
        var valueMotherPhone = NormalizeOptional(profile.MotherPhone, nameof(profile.MotherPhone), 30);
        var valueGuardianName = NormalizeOptional(profile.GuardianName, nameof(profile.GuardianName), 200);
        var valueGuardianRelationship = NormalizeOptional(profile.GuardianRelationship, nameof(profile.GuardianRelationship), 50);
        var valueGuardianPhone = NormalizeOptional(profile.GuardianPhone, nameof(profile.GuardianPhone), 30);
        var valueGuardianAddress = NormalizeOptional(profile.GuardianAddress, nameof(profile.GuardianAddress), 500);
        var valueFaculty = NormalizeOptional(profile.Faculty, nameof(profile.Faculty), 150);
        var valueDepartment = NormalizeOptional(profile.Department, nameof(profile.Department), 150);
        var valueProgram = NormalizeOptional(profile.Program, nameof(profile.Program), 150);
        var valueAcademicSession = NormalizeOptional(profile.AcademicSession, nameof(profile.AcademicSession), 30);
        var valueBatch = NormalizeOptional(profile.Batch, nameof(profile.Batch), 50);
        var valueSemester = NormalizeOptional(profile.Semester, nameof(profile.Semester), 30);
        var valueSection = NormalizeOptional(profile.Section, nameof(profile.Section), 30);
        var valueAdmissionType = NormalizeOptional(profile.AdmissionType, nameof(profile.AdmissionType), 50);
        var valueStudyShift = NormalizeOptional(profile.StudyShift, nameof(profile.StudyShift), 30);
        var valueRemarks = NormalizeOptional(profile.Remarks, nameof(profile.Remarks), 1000);

        UniCore.Validation.StudentValidation.Ensure(
            "DateOfBirth",
            profile.DateOfBirth?.ToString(
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture));

        UniCore.Validation.StudentValidation.Ensure(
            "AdmissionDate",
            profile.AdmissionDate?.ToString(
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture));

        var dateError =
            UniCore.Validation.StudentValidation.ValidateDates(
                profile.DateOfBirth, profile.AdmissionDate);

        if (dateError != null)
            throw new ArgumentException(dateError);

var status = NormalizeRequired(
            profile.Status, nameof(profile.Status), 30);

        string[] allowedStatuses =
        [
            "Active", "Inactive", "On leave",
            "Suspended", "Dropped out", "Transferred",
            "Graduated", "Archived"
        ];

        if (!allowedStatuses.Contains(status))
            throw new ArgumentException("Invalid student status.");

        ValidateEmail(valuePersonalEmail, nameof(profile.PersonalEmail));
        ValidateEmail(valueInstitutionalEmail, nameof(profile.InstitutionalEmail));

        BanglaName = valueBanglaName;
        Gender = valueGender;
        BloodGroup = valueBloodGroup;
        Nationality = valueNationality;
        AdmissionNumber = valueAdmissionNumber;
        RegistrationNumber = valueRegistrationNumber;
        RollNumber = valueRollNumber;
        Phone = valuePhone;
        AlternativePhone = valueAlternativePhone;
        PersonalEmail = valuePersonalEmail;
        InstitutionalEmail = valueInstitutionalEmail;
        PresentAddress = valuePresentAddress;
        PermanentAddress = valuePermanentAddress;
        FatherName = valueFatherName;
        FatherOccupation = valueFatherOccupation;
        FatherPhone = valueFatherPhone;
        MotherName = valueMotherName;
        MotherOccupation = valueMotherOccupation;
        MotherPhone = valueMotherPhone;
        GuardianName = valueGuardianName;
        GuardianRelationship = valueGuardianRelationship;
        GuardianPhone = valueGuardianPhone;
        GuardianAddress = valueGuardianAddress;
        Faculty = valueFaculty;
        Department = valueDepartment;
        Program = valueProgram;
        AcademicSession = valueAcademicSession;
        Batch = valueBatch;
        Semester = valueSemester;
        Section = valueSection;
        AdmissionType = valueAdmissionType;
        StudyShift = valueStudyShift;
        Remarks = valueRemarks;

        DateOfBirth = profile.DateOfBirth;
        AdmissionDate = profile.AdmissionDate;
        Status = status;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public StudentProfile GetProfile()
    {
        return new StudentProfile
        {
            BanglaName = this.BanglaName,
            Gender = this.Gender,
            BloodGroup = this.BloodGroup,
            Nationality = this.Nationality,
            AdmissionNumber = this.AdmissionNumber,
            RegistrationNumber = this.RegistrationNumber,
            RollNumber = this.RollNumber,
            Phone = this.Phone,
            AlternativePhone = this.AlternativePhone,
            PersonalEmail = this.PersonalEmail,
            InstitutionalEmail = this.InstitutionalEmail,
            PresentAddress = this.PresentAddress,
            PermanentAddress = this.PermanentAddress,
            FatherName = this.FatherName,
            FatherOccupation = this.FatherOccupation,
            FatherPhone = this.FatherPhone,
            MotherName = this.MotherName,
            MotherOccupation = this.MotherOccupation,
            MotherPhone = this.MotherPhone,
            GuardianName = this.GuardianName,
            GuardianRelationship = this.GuardianRelationship,
            GuardianPhone = this.GuardianPhone,
            GuardianAddress = this.GuardianAddress,
            Faculty = this.Faculty,
            Department = this.Department,
            Program = this.Program,
            AcademicSession = this.AcademicSession,
            Batch = this.Batch,
            Semester = this.Semester,
            Section = this.Section,
            AdmissionType = this.AdmissionType,
            StudyShift = this.StudyShift,
            Remarks = this.Remarks,
            DateOfBirth = this.DateOfBirth,
            AdmissionDate = this.AdmissionDate,
            Status = this.Status
        };
    }

    private static string? NormalizeOptional(
        string? value,
        string parameterName,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var normalized = value.Trim();

        UniCore.Validation.StudentValidation.Ensure(
            parameterName, normalized);

        if (normalized.Length > maxLength)
            throw new ArgumentException(
                "Value exceeds the permitted length.",
                parameterName);

        return normalized;
    }

    private static void ValidateEmail(
        string? value,
        string parameterName)
    {
        if (value is not null &&
            (!System.Net.Mail.MailAddress.TryCreate(value, out var address)
             || !string.Equals(address.Address, value,
                 StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException(
                "Invalid email address.", parameterName);
        }
    }
    private static string NormalizeRequired(
        string value,
        string parameterName,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Value cannot be empty or whitespace.",
                parameterName);
        }

        var normalized = string.Join(
            ' ',
            value.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));

        var validationKey = char.ToUpperInvariant(parameterName[0])
            + parameterName.Substring(1);

        UniCore.Validation.StudentValidation.Ensure(
            validationKey, normalized);

        if (normalized.Length > maxLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {maxLength} characters.",
                parameterName);
        }

        return normalized;
    }
}
