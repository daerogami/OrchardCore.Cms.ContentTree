using OrchardCore.ContentManagement;

namespace OrchardCore.Cms.ContentTree.ViewModels;

public class ContentTreeItemViewModel
{
    public string? ParentContentItemId { get; set; }
    public required string ContentItemId { get; set; }
    public required string DisplayText { get; set; }
    public required string IconClasses { get; set; }
    public bool HasChildren { get; set; }
}
