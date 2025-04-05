using Microsoft.AspNetCore.Mvc;
using OrchardCore.Admin;
using OrchardCore.Cms.ContentTree.ViewModels;
using OrchardCore.ContentManagement.Metadata;

namespace OrchardCore.Cms.ContentTree.Controllers;

[Admin]
public class HierarchyNewPageController : Controller
{
    private readonly IContentDefinitionManager _contentDefinitionManager;

    public HierarchyNewPageController(IContentDefinitionManager contentDefinitionManager) =>
        _contentDefinitionManager = contentDefinitionManager;

    public async Task<IActionResult> Index()
    {
        var contentTypes = (await _contentDefinitionManager.ListTypeDefinitionsAsync())
            .Where(ct => ct.Settings.ContainsKey("HierarchyEnabled"))
            .Select(ct => new HierarchyNewPageViewModel { Name = ct.Name, DisplayName = ct.DisplayName });

        return PartialView("_HierarchyNewPage", contentTypes);
    }
}
