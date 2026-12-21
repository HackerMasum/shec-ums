using ShEC.UMS.App.Models.Authentication;

namespace ShEC.UMS.App.Services.Storage;

public interface ISessionStorage
{
    Task SaveAsync(StoredSession session);

    Task<StoredSession?> LoadAsync();

    Task ClearAsync();
}
