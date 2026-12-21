using ShEC.UMS.App.Models.Authentication;
using ShEC.UMS.App.Models.Navigation;

namespace ShEC.UMS.App.Services.Navigation;

public sealed class NavigationService : INavigationService
{
    private static readonly IReadOnlyList<NavigationModule> Modules =
        Array.AsReadOnly(new[]
        {
            new NavigationModule(
                ModuleKey.Dashboard,
                "Dashboard",
                "Overview",
                "Institutional overview and operational summary.",
                "DB",
                true),

            new NavigationModule(
                ModuleKey.Students,
                "Students",
                "Management",
                "Manage student records and enrollment information.",
                "ST",
                false),

            new NavigationModule(
                ModuleKey.Academic,
                "Academic Management",
                "Management",
                "Manage departments, programs, semesters and courses.",
                "AC",
                false),

            new NavigationModule(
                ModuleKey.Teachers,
                "Teachers",
                "Management",
                "Manage faculty information and assignments.",
                "TC",
                false),

            new NavigationModule(
                ModuleKey.Attendance,
                "Attendance",
                "Management",
                "Manage student attendance records.",
                "AT",
                false),

            new NavigationModule(
                ModuleKey.Examinations,
                "Examinations",
                "Management",
                "Manage examinations and academic results.",
                "EX",
                false),

            new NavigationModule(
                ModuleKey.Accounts,
                "Accounts",
                "Management",
                "Manage institutional fees and financial records.",
                "FN",
                false),

            new NavigationModule(
                ModuleKey.Users,
                "Users & Roles",
                "Administration",
                "Manage user accounts and system permissions.",
                "UR",
                false),

            new NavigationModule(
                ModuleKey.Settings,
                "Settings",
                "Administration",
                "View application and account preferences.",
                "SE",
                false)
        });

    public IReadOnlyList<NavigationModule> GetModules(
        AuthenticatedUser user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return Array.AsReadOnly(
            Modules
                .Where(module => CanAccess(user, module.Key))
                .ToArray());
    }

    public bool CanAccess(
        AuthenticatedUser user,
        ModuleKey module)
    {
        ArgumentNullException.ThrowIfNull(user);

        var isSuperAdmin =
            user.IsInRole(SystemRoles.SuperAdmin);

        var isAdministrator =
            isSuperAdmin ||
            user.IsInRole(SystemRoles.Admin);

        return module switch
        {
            ModuleKey.Dashboard => true,
            ModuleKey.Settings => true,

            ModuleKey.Users => isSuperAdmin,

            ModuleKey.Students or
            ModuleKey.Academic or
            ModuleKey.Teachers or
            ModuleKey.Attendance or
            ModuleKey.Examinations or
            ModuleKey.Accounts => isAdministrator,

            _ => false
        };
    }
}
