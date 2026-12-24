using UniCore.App.Models.Students;
using UniCore.App.Services.Api;

namespace UniCore.App.Services.Students;

public sealed class StudentApi(
    IAuthenticatedApiClient client) : IStudentApi
{
    private const string Endpoint = "api/students/";

    public async Task<IReadOnlyList<StudentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await client.GetAsync<List<StudentResponse>>(
            Endpoint, cancellationToken);
    }

    public Task<StudentResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return client.GetAsync<StudentResponse>(
            $"{Endpoint}{id}", cancellationToken);
    }

    public Task<StudentResponse> CreateAsync(
        CreateStudentRequest request,
        CancellationToken cancellationToken = default)
    {
        return client.PostAsync<StudentResponse>(
            Endpoint, request, cancellationToken);
    }

    public Task<StudentResponse> UpdateAsync(
        Guid id,
        UpdateStudentRequest request,
        CancellationToken cancellationToken = default)
    {
        return client.PutAsync<StudentResponse>(
            $"{Endpoint}{id}", request, cancellationToken);
    }
}