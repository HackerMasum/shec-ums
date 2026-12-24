using UniCore.App.Models.Teachers;
using UniCore.App.Services.Api;

namespace UniCore.App.Services.Teachers;

public sealed class TeacherApi(IAuthenticatedApiClient client)
{
    private const string Endpoint = "api/teachers/";
    public Task<List<TeacherResponse>> GetAllAsync() => client.GetAsync<List<TeacherResponse>>(Endpoint);
    public Task<TeacherResponse> SaveAsync(Guid? id, TeacherData data)
        => id.HasValue ? client.PutAsync<TeacherResponse>($"{Endpoint}{id}", data)
            : client.PostAsync<TeacherResponse>(Endpoint, data);
    public Task<List<TeacherAssignmentResponse>> GetAssignmentsAsync(Guid id)
        => client.GetAsync<List<TeacherAssignmentResponse>>($"{Endpoint}{id}/courses");
    public Task<TeacherAssignmentResponse> AssignAsync(Guid id, Guid courseId)
        => client.PostAsync<TeacherAssignmentResponse>($"{Endpoint}{id}/courses", new TeacherAssignmentRequest(courseId));
    public Task RemoveAssignmentAsync(Guid id, Guid assignmentId)
        => client.DeleteAsync($"{Endpoint}{id}/courses/{assignmentId}");
}
