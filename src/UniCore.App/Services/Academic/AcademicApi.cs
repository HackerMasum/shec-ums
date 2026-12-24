using UniCore.App.Models.Academic;
using UniCore.App.Services.Api;

namespace UniCore.App.Services.Academic;

public sealed class AcademicApi(IAuthenticatedApiClient client)
{
    private static string Endpoint(string kind) => $"api/academic/{kind}";

    public Task<List<AcademicResponse>> GetAllAsync(string kind)
        => client.GetAsync<List<AcademicResponse>>(Endpoint(kind));

    public Task<AcademicResponse> SaveAsync(string kind, Guid? id, AcademicData data)
        => id.HasValue
            ? client.PutAsync<AcademicResponse>($"{Endpoint(kind)}/{id}", data)
            : client.PostAsync<AcademicResponse>(Endpoint(kind), data);
}
