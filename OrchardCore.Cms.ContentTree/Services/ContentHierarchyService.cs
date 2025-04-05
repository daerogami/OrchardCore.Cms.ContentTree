using OrchardCore.Cms.ContentTree.Indexers;
using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.ContentManagement;
using YesSql;

namespace OrchardCore.Cms.ContentTree.Services;

public class ContentHierarchyService
{
    private readonly ISession _session;
    private readonly IContentManager _contentManager;

    public ContentHierarchyService(ISession session, IContentManager contentManager)
    {
        _session = session;
        _contentManager = contentManager;
    }

    public Task<IEnumerable<ContentItem>> SearchAsync(string search, string? excludeContentId = null)
    {
        var query = _session.Query<ContentItem, ContentItemWithParentPartIndex>(x => x.Latest);

        if (!string.IsNullOrWhiteSpace(excludeContentId))
        {
            query.Where(x => x.ContentItemId != excludeContentId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Where(x => x.DisplayText.Contains(search));
        }

        query.OrderByDescending(x => x.CreatedUtc);

        return query.Skip(0).Take(10).ListAsync();
    }

    public Task<IEnumerable<ContentItem>> GetRootsAsync()
    {
        var query = _session.Query<ContentItem, ContentItemWithParentPartIndex>(x => x.Latest);
        query.Where(x => x.ParentContentPartParentContentId == null);
        return query.ListAsync();
    }

    public async Task<int> CountChildrenAsync(string parentContentItemId)
    {
        var parentContent = await _contentManager.GetAsync(parentContentItemId);
        var parentCachedPath = parentContent.As<ParentPart>().GetChildrensCachedPath;

        var query = _session.Query<ContentItem, ContentItemWithParentPartIndex>(x => x.Latest)
            .Where(x => x.CachedPath != null && x.CachedPath.StartsWith(parentCachedPath));

        return await query.CountAsync();
    }

    public async Task<IEnumerable<ContentItem>> GetChildrenAsync(string parentContentItemId)
    {
        var parentContent = await _contentManager.GetAsync(parentContentItemId);
        var parentCachedPath = parentContent.As<ParentPart>().GetChildrensCachedPath;

        var query = _session.Query<ContentItem, ContentItemWithParentPartIndex>(x => x.Latest)
            .Where(x => x.CachedPath != null && x.CachedPath.StartsWith(parentCachedPath));

        return await query.ListAsync();
    }

    public Task<ContentItem> GetParentAsync(string contentItemId)
    {
        var query = _session.Query<ContentItem, ContentItemWithParentPartIndex>(x => x.Latest);
        return query
            .Where(x => x.ContentItemId == contentItemId)
            .FirstOrDefaultAsync();
    }

    public async Task<string> GenerateCachedPathAsync(ContentItem? parentContentItem)
    {
        var part = parentContentItem?.As<ParentPart>();
        if (part == null) return string.Empty;

        List<string> segments = [];
        var current = parentContentItem;

        while (current != null)
        {
            // TODO: probably need to use full ContentItemIds
            segments.Insert(0, current.ContentItemId[..8]);
            var nextPartId = current.ContentItem.As<ParentPart>()?.ParentContentItemId;
            current = await _contentManager.GetAsync(nextPartId);
        }

        return string.Join('/', segments);
    }
}
