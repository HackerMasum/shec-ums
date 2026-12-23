using UniCore.App.Models.Authentication;
using UniCore.App.Models.Navigation;

namespace UniCore.App.Services.Navigation;

public interface INavigationService
{
    IReadOnlyList<NavigationModule> GetModules(
        AuthenticatedUser user);

    bool CanAccess(
        AuthenticatedUser user,
        ModuleKey module);
}
