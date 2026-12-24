using System;
using System.Linq;
using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace UniCore.Validation;

public static class StudentValidation
{
    private static bool Match(string value, string pattern)
        => Regex.IsMatch(value, pattern,
            RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(200));

    public static string NormalizeStudentNumber(string value)
        => string.Join(' ', value.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries));

public static string? Validate(
        string key, string? input)
    {
        var v = input?.Trim();

        if (string.IsNullOrWhiteSpace(v))
            return key is "StudentNumber" or "FirstName" or "LastName"
                ? "This field is required." : null;

        if (key == "StudentNumber")
            v = NormalizeStudentNumber(v);

        int max = key switch
        {
            "StudentNumber" or "AdmissionNumber"
                or "RegistrationNumber" or "RollNumber"
                or "Batch" or "AdmissionType"
                or "GuardianRelationship" => 50,

            "FirstName" or "LastName"
                or "FatherOccupation"
                or "MotherOccupation" => 100,

            "BanglaName" or "FatherName"
                or "MotherName" or "GuardianName" => 200,

            "Nationality" => 80,
            "Faculty" or "Department" or "Program" => 150,
            "Remarks" => 1000,
            "BloodGroup" => 10,
            _ when key.EndsWith("Address") => 500,
            _ when key.EndsWith("Email") => 254,
            _ => 30
        };

        if (v.Length > max)
            return $"Maximum {max} characters allowed.";

        if (key is "FirstName" or "LastName"
            or "FatherName" or "MotherName" or "GuardianName")
        {
            if (!Match(v, @"^[\p{L}\p{M} .'\u2019-]+$")
                || !v.Any(char.IsLetter))
                return "Use letters and valid name punctuation only.";
        }

        if (key == "BanglaName")
        {
            if (!Match(v,
                @"^[\u0980-\u09FF .'\u2019\u200C\u200D-]+$")
                || Match(v, @"[\u09E6-\u09EF]")
                || !v.Any(char.IsLetter))
                return "Enter a valid Bengali name.";
        }

        if (key is "StudentNumber" or "AdmissionNumber"
            or "RegistrationNumber" or "RollNumber")
        {
            if (!Match(v, @"^[A-Za-z0-9][A-Za-z0-9/_. -]*$"))
                return "Use letters, digits, spaces, slash, dot, hyphen or underscore.";
        }

        if (key.EndsWith("Phone"))
        {
            if (!Match(v, @"^\+?[0-9 ()-]+$"))
                return "Phone number contains invalid characters.";

            var phone = Regex.Replace(v, @"[ ()-]", "");

            bool valid =
                Match(phone, @"^01[3-9][0-9]{8}$")
                || Match(phone, @"^\+8801[3-9][0-9]{8}$")
                || (Match(phone, @"^\+[1-9][0-9]{6,14}$")
                    && !phone.StartsWith("+880"));

            if (!valid)
                return "Use a valid mobile number or international format.";
        }

        if (key.EndsWith("Email"))
        {
            if (!MailAddress.TryCreate(v, out var mail)
                || !string.Equals(mail.Address, v,
                    StringComparison.OrdinalIgnoreCase)
                || !Match(mail.Host,
                    @"^[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?(?:\.[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)+$")
                || !Match(mail.Host, @"\.[A-Za-z]{2,63}$"))
                return "Enter a valid email such as student@example.com.";
        }

        if (key == "AcademicSession")
        {
            var session = Regex.Match(v,
                @"^([0-9]{4})(?:[-/–]([0-9]{4}))?$");

            if (!session.Success)
                return "Use YYYY or YYYY-YYYY format.";

            int start = int.Parse(session.Groups[1].Value,
                CultureInfo.InvariantCulture);

            if (start < 1900 || start > DateTime.Today.Year + 2)
                return "Academic session year is outside the valid range.";

            if (session.Groups[2].Success
                && int.Parse(session.Groups[2].Value,
                    CultureInfo.InvariantCulture) != start + 1)
                return "Academic session must contain consecutive years.";
        }

        if (key == "Semester"
            && !Match(v, @"^(?:[1-9]|1[0-2]|1st|2nd|3rd|[4-9]th|1[0-2]th)$"))
            return "Select a valid semester.";

        if (key == "DateOfBirth" || key == "AdmissionDate")
        {
            if (!DateOnly.TryParseExact(v, "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
                return "Enter a valid date.";

            if (key == "DateOfBirth"
                && date >= DateOnly.FromDateTime(DateTime.Today))
                return "Birth date must be before today.";
        }

        string[]? allowed = key switch
        {
            "Gender" => new[] { "Male", "Female", "Other" },
            "BloodGroup" => new[] {
                "A+", "A-", "B+", "B-",
                "AB+", "AB-", "O+", "O-" },
            "StudyShift" => new[] { "Day", "Evening" },
            "AdmissionType" => new[] {
                "Regular", "Transfer", "International" },
            "Status" => new[] {
                "Active", "Inactive", "On leave", "Suspended",
                "Dropped out", "Transferred", "Graduated", "Archived" },
            _ => null
        };

        if (allowed != null && !allowed.Contains(v))
            return "Select a valid option.";

        return null;
    }

    public static string? ValidateDates(
        DateOnly? birth, DateOnly? admission)
    {
        if (birth.HasValue && admission.HasValue
            && admission.Value <= birth.Value)
            return "Admission date must be after birth date.";

        return null;
    }

    public static void Ensure(string key, string? value)
    {
        var error = Validate(key, value);

        if (error != null)
            throw new ArgumentException(error, key);
    }
}