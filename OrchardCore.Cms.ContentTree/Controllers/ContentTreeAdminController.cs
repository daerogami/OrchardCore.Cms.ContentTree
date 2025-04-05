using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrchardCore.Admin;
using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.Cms.ContentTree.Services;
using OrchardCore.Cms.ContentTree.ViewModels;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display;
using OrchardCore.ContentManagement.Display.ViewModels;
using OrchardCore.Contents;
using OrchardCore.DisplayManagement.ModelBinding;
using OrchardCore.Security.Permissions;

namespace OrchardCore.Cms.ContentTree.Controllers;

[Admin]
public class ContentTreeAdminController : Controller, IUpdateModel
{
    private readonly IAuthorizationService _authorizationService;
    private readonly IContentManager _contentManager;
    private readonly IContentItemDisplayManager _contentItemDisplayManager;
    private readonly ContentHierarchyService _contentHierarchyService;

    public ContentTreeAdminController(
        IAuthorizationService authorizationService,
        IContentManager contentManager,
        IContentItemDisplayManager contentItemDisplayManager,
        ContentHierarchyService contentHierarchyService)
    {
        _authorizationService = authorizationService;
        _contentHierarchyService = contentHierarchyService;
        _contentManager = contentManager;
        _contentItemDisplayManager = contentItemDisplayManager;
    }

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> SearchContentItems(string search, string? excludeContentId = null)
    {
        var orphans = await _contentHierarchyService.SearchAsync(search, excludeContentId);

        var results = orphans.Select(x => new { value = x.ContentItemId, text = x.DisplayText }).ToList();
        return Json(results);
    }

    [HttpGet]
    public async Task<IActionResult> GetChildren(string? contentItemId = null)
    {
        IEnumerable<ContentItem> nodes;
        nodes = contentItemId is null
            ? await _contentHierarchyService.GetRootsAsync()
            : await _contentHierarchyService.GetChildrenAsync(contentItemId);

        var results = nodes
            .Select(x =>
            {
                var parentPart = x.As<ParentPart>();
                return new ContentTreeItemViewModel
                {
                    ParentContentItemId = parentPart?.ParentContentItemId,
                    ContentItemId = x.ContentItemId,
                    DisplayText = x.DisplayText,
                    IconClasses = string.Empty,
                };
            })
            .ToList();

        // TODO: Need to figure out how to refactor this into the contentHierarchyService's query
        foreach (var item in results)
        {
            item.HasChildren = (await _contentHierarchyService.CountChildrenAsync(item.ContentItemId)) > 0;
        }

        return Json(results);
    }

    public async Task<IActionResult> GetNode(string contentItemId)
    {
        var children = (await _contentHierarchyService.GetChildrenAsync(contentItemId))
            .Select(x =>
            {
                var parentPart = x.As<ParentPart>();
                return new ContentTreeItemViewModel
                {
                    ParentContentItemId = parentPart?.ParentContentItemId,
                    ContentItemId = x.ContentItemId,
                    DisplayText = x.DisplayText,
                    IconClasses = string.Empty,
                };
            });

        return PartialView("_HierarchyNodeList", children);
    }

    [Admin]
    public async Task<IActionResult> EditContentItemPartial(string contentItemId)
    {
        var contentItem = await _contentManager.GetAsync(contentItemId, VersionOptions.Latest);

        if (contentItem == null)
        {
            return NotFound();
        }

        if (!await IsAuthorizedAsync(CommonPermissions.EditContent, contentItem))
        {
            return Forbid();
        }

        var model = await _contentItemDisplayManager.BuildEditorAsync(contentItem, this, false);

        return PartialView("_EditContent", model);
    }

    [Admin]
    [HttpPost]
    public async Task<IActionResult> EditContentItemPartial(ContentItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        var contentItem = await _contentManager.GetAsync(model.ContentItem.ContentItemId, VersionOptions.Latest);
        if (contentItem == null)
        {
            return Json(new { success = false, message = "Content item not found." });
        }

        // TODO: Update content item properties

        await _contentManager.UpdateAsync(contentItem);

        return Json(new { success = true });
    }

    private Task<bool> IsAuthorizedAsync(Permission permission)
        => _authorizationService.AuthorizeAsync(User, permission);

    private Task<bool> IsAuthorizedAsync(Permission permission, object resource)
        => _authorizationService.AuthorizeAsync(User, permission, resource);
}
