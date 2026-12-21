using ShEC.UMS.App.Models.Authentication;
using ShEC.UMS.App.Models.Navigation;

namespace ShEC.UMS.App.Services.Navigation;

public interface INavigationService
{
    IReadOnlyList<NavigationModule> GetModules(
        AuthenticatedUser user);

    bool CanAccess(
        AuthenticatedUser user,
        ModuleKey module);
}
