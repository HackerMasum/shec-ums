namespace ShEC.UMS.Application.Students;

public sealed class StudentNumberAlreadyExistsException(
    string studentNumber)
    : Exception($"Student number '{studentNumber}' already exists.")
{
    public string StudentNumber { get; } = studentNumber;
}
