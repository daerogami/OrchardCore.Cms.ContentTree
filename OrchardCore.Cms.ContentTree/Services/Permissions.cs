using OrchardCore.Security.Permissions;

namespace OrchardCore.Cms.ContentTree.Services;

public class Permissions : IPermissionProvider
{
    public static readonly Permission ManageHierarchy = new Permission("ManageHierarchy", "Manage Hierarchy Content");

    public Task<IEnumerable<Permission>> GetPermissionsAsync()
    {
        return Task.FromResult<IEnumerable<Permission>>(
        [
            ManageHierarchy
        ]);
    }

    public IEnumerable<PermissionStereotype> GetDefaultStereotypes()
    {
        return
        [
            new PermissionStereotype
            {
                Name = "Administrator",
                Permissions = new[] { ManageHierarchy }
            }
        ];
    }
}
