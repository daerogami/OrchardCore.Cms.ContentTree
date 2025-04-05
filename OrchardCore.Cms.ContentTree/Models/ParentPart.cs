using OrchardCore.ContentManagement;
using System.Text.Json.Serialization;

namespace OrchardCore.Cms.ContentTree.Models;

public class ParentPart : ContentPart
{
    public string? ParentContentItemId { get; set; }

    [JsonIgnore]
    public ContentItem? Parent { get; set; }

    public int? Level { get; set; }

    public string? CachedPath { get; set; }

    public int Position { get; set; }

    [JsonIgnore]
    public string GetChildrensCachedPath => $"{CachedPath}{(string.IsNullOrWhiteSpace(CachedPath) ? string.Empty : "/")}{ContentItem.ContentItemId[..8]}";
}
