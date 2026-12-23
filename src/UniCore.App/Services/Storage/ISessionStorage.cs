using UniCore.App.Models.Authentication;

namespace UniCore.App.Services.Storage;

public interface ISessionStorage
{
    Task SaveAsync(StoredSession session);

    Task<StoredSession?> LoadAsync();

    Task ClearAsync();
}
