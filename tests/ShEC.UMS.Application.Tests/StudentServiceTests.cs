using ShEC.UMS.Application.Students;
using ShEC.UMS.Domain.Students;

namespace ShEC.UMS.Application.Tests;

public sealed class StudentServiceTests
{
    [Fact]
    public async Task CreateAsync_WithValidRequest_CreatesStudent()
    {
        var repository = new FakeStudentRepository();
        var service = new StudentService(repository);

        var result = await service.CreateAsync(
            new CreateStudentRequest("CSE-001", "Masum", "Talukdar"));

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("CSE-001", result.StudentNumber);
        Assert.Equal("Masum", result.FirstName);
        Assert.Equal("Talukdar", result.LastName);
        Assert.Equal("Masum Talukdar", result.FullName);
        Assert.Equal(1, repository.AddCount);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateStudentNumber_ThrowsException()
    {
        var existingStudent = Student.Create(
            "CSE-001", "Existing", "Student");

        var repository = new FakeStudentRepository([existingStudent]);
        var service = new StudentService(repository);

        await Assert.ThrowsAsync<StudentNumberAlreadyExistsException>(
            () => service.CreateAsync(
                new CreateStudentRequest(
                    "CSE-001", "New", "Student")));

        Assert.Equal(0, repository.AddCount);
    }

    [Fact]
    public async Task CreateAsync_WithBlankStudentNumber_ThrowsException()
    {
        var repository = new FakeStudentRepository();
        var service = new StudentService(repository);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(
                new CreateStudentRequest("", "Masum", "Talukdar")));

        Assert.Equal(0, repository.AddCount);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidFirstName_ThrowsException()
    {
        var repository = new FakeStudentRepository();
        var service = new StudentService(repository);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(
                new CreateStudentRequest("CSE-001", "", "Talukdar")));

        Assert.Equal(0, repository.AddCount);
    }

    [Fact]
    public async Task CreateAsync_WithNullRequest_ThrowsException()
    {
        var repository = new FakeStudentRepository();
        var service = new StudentService(repository);

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => service.CreateAsync(null!));

        Assert.Equal(0, repository.AddCount);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedStudents()
    {
        var students = new[]
        {
            Student.Create("CSE-001", "Masum", "Talukdar"),
            Student.Create("CSE-002", "Test", "Student")
        };

        var repository = new FakeStudentRepository(students);
        var service = new StudentService(repository);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Masum Talukdar", result[0].FullName);
        Assert.Equal("Test Student", result[1].FullName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenStudentExists_ReturnsStudent()
    {
        var student = Student.Create(
            "CSE-001", "Masum", "Talukdar");

        var repository = new FakeStudentRepository([student]);
        var service = new StudentService(repository);

        var result = await service.GetByIdAsync(student.Id);

        Assert.NotNull(result);
        Assert.Equal(student.Id, result.Id);
        Assert.Equal("CSE-001", result.StudentNumber);
        Assert.Equal("Masum Talukdar", result.FullName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenStudentDoesNotExist_ReturnsNull()
    {
        var repository = new FakeStudentRepository();
        var service = new StudentService(repository);

        var result = await service.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_UpdatesStudent()
    {
        var student = Student.Create("CSE-001", "Old", "Name");
        var id = student.Id;
        var repository = new FakeStudentRepository([student]);
        var service = new StudentService(repository);

        var result = await service.UpdateAsync(
            id, new UpdateStudentRequest("CSE-002", "New", "Name"));

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("CSE-002", result.StudentNumber);
        Assert.Equal("New Name", result.FullName);
    }

    [Fact]
    public async Task UpdateAsync_WithSameNumber_Succeeds()
    {
        var student = Student.Create("CSE-001", "Old", "Name");
        var service = new StudentService(
            new FakeStudentRepository([student]));

        var result = await service.UpdateAsync(
            student.Id,
            new UpdateStudentRequest("CSE-001", "New", "Name"));

        Assert.NotNull(result);
        Assert.Equal("New Name", result.FullName);
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateNumber_Throws()
    {
        var first = Student.Create("CSE-001", "First", "Student");
        var second = Student.Create("CSE-002", "Second", "Student");

        var service = new StudentService(
            new FakeStudentRepository([first, second]));

        await Assert.ThrowsAsync<StudentNumberAlreadyExistsException>(
            () => service.UpdateAsync(
                first.Id,
                new UpdateStudentRequest("CSE-002", "New", "Name")));

        Assert.Equal("CSE-001", first.StudentNumber);
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ReturnsNull()
    {
        var service = new StudentService(new FakeStudentRepository());

        var result = await service.UpdateAsync(
            Guid.NewGuid(),
            new UpdateStudentRequest("CSE-001", "First", "Last"));

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidValues_Throws()
    {
        var student = Student.Create("CSE-001", "First", "Last");
        var service = new StudentService(
            new FakeStudentRepository([student]));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.UpdateAsync(
                student.Id,
                new UpdateStudentRequest("CSE-002", "", "Last")));

        Assert.Equal("CSE-001", student.StudentNumber);
        Assert.Equal("First", student.FirstName);
    }

    [Fact]
    public async Task DeleteAsync_WhenStudentExists_RemovesStudent()
    {
        var student = Student.Create("CSE-001", "First", "Last");
        var repository = new FakeStudentRepository([student]);
        var service = new StudentService(repository);

        Assert.True(await service.DeleteAsync(student.Id));
        Assert.Null(await service.GetByIdAsync(student.Id));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_ReturnsFalse()
    {
        var service = new StudentService(new FakeStudentRepository());

        Assert.False(await service.DeleteAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateAsync_WithNormalizedDuplicate_Throws()
    {
        var student = Student.Create("CSE 001", "First", "Last");
        var service = new StudentService(
            new FakeStudentRepository([student]));

        await Assert.ThrowsAsync<StudentNumberAlreadyExistsException>(
            () => service.CreateAsync(
                new CreateStudentRequest(" CSE   001 ", "New", "Name")));
    }

    private sealed class FakeStudentRepository(
        IEnumerable<Student>? initialStudents = null)
        : IStudentRepository
    {
        private readonly List<Student> _students =
            initialStudents?.ToList() ?? [];

        public int AddCount { get; private set; }

        public Task<IReadOnlyList<Student>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Student> result = _students.ToArray();
            return Task.FromResult(result);
        }

        public Task<Student?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var student = _students.FirstOrDefault(
                item => item.Id == id);

            return Task.FromResult(student);
        }

        public Task<bool> StudentNumberExistsAsync(
            string studentNumber,
            CancellationToken cancellationToken = default)
        {
            var exists = _students.Any(
                item => string.Equals(
                    item.StudentNumber,
                    studentNumber,
                    StringComparison.Ordinal));

            return Task.FromResult(exists);
        }

        public Task AddAsync(
            Student student,
            CancellationToken cancellationToken = default)
        {
            _students.Add(student);
            AddCount++;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(
            Student student,
            CancellationToken cancellationToken = default)
        {
            var index = _students.FindIndex(
                item => item.Id == student.Id);

            if (index >= 0)
                _students[index] = student;

            return Task.CompletedTask;
        }

        public Task DeleteAsync(
            Student student,
            CancellationToken cancellationToken = default)
        {
            _students.RemoveAll(item => item.Id == student.Id);
            return Task.CompletedTask;
        }
    }
}
