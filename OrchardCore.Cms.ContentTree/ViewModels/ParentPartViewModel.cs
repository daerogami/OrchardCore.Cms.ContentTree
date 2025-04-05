using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.Cms.ContentTree.Settings;
using OrchardCore.ContentManagement;

namespace OrchardCore.Cms.ContentTree.ViewModels;

public class ParentPartViewModel
{
    public string? ParentContentItemId { get; set; } = string.Empty;

    [BindNever]
    public IEnumerable<SelectListItem> RecentContentItems { get; set; } = [];

    [BindNever]
    public ContentItem? ContentItem { get; set; }

    [BindNever]
    public ParentPart? ParentPart { get; set; }

    [BindNever]
    public ParentPartSettings? Settings { get; set; }
}
