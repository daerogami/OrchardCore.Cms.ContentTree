using Microsoft.Extensions.Localization;
using OrchardCore.Cms.ContentTree.Services;
using OrchardCore.Navigation;

namespace OrchardCore.Cms.ContentTree;

public class AdminMenu : INavigationProvider
{
    private readonly IStringLocalizer T;

    public AdminMenu(IStringLocalizer<AdminMenu> localizer) => T = localizer;

    public ValueTask BuildNavigationAsync(string name, NavigationBuilder builder)
    {
        if (!string.Equals(name, "admin", StringComparison.OrdinalIgnoreCase))
        {
            return ValueTask.CompletedTask;
        }

        builder
            .Add(T["Hierarchy"], "0", hierarchy => hierarchy
                .AddClass("hierarchy")
                .Id("hierarchy")
                .Action("Index", "ContentTreeAdmin", new { area = "OrchardCore.Cms.ContentTree" })
                .Permission(Permissions.ManageHierarchy)
                .LocalNav()
            );

        return ValueTask.CompletedTask;
    }
}
