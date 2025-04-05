using Microsoft.Extensions.Localization;
using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.Cms.ContentTree.Services;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Handlers;

namespace OrchardCore.Cms.ContentTree.Handlers;

public class ParentPartHandler : ContentPartHandler<ParentPart>
{
    private readonly IContentManager _contentManager;
    protected readonly IStringLocalizer S;
    private readonly ContentHierarchyService _contentHierarchyService;

    public ParentPartHandler(
        IContentManager contentManager,
        IStringLocalizer<ParentPartHandler> stringLocalizer,
        ContentHierarchyService contentHierarchyService)
    {
        _contentManager = contentManager;
        S = stringLocalizer;
        _contentHierarchyService = contentHierarchyService;
    }

    public override async Task UpdatedAsync(UpdateContentContext context, ParentPart part)
    {
        await ConfigureHierarchyAsync(part);
        await base.UpdatedAsync(context, part);
    }

    public override async Task CreatedAsync(CreateContentContext context, ParentPart part)
    {
        await ConfigureHierarchyAsync(part);
        await base.CreatedAsync(context, part);
    }

    public override async Task LoadingAsync(LoadContentContext context, ParentPart part)
    {
        if (!string.IsNullOrWhiteSpace(part.ParentContentItemId))
        {
            part.Parent = await _contentManager.GetAsync(part.ParentContentItemId);
        }

        await base.LoadingAsync(context, part);
    }

    // When is this called? Can this own our invariants to enforce requried fields and prevent cycles?
    protected override Task ValidatingAsync(ValidateContentPartContext context, ParentPart part)
    {
        if (string.IsNullOrEmpty(part.ParentContentItemId))
        {
            context.Fail(S["A value is required for ParentContentItemId."], nameof(part.ParentContentItemId));
        }

        if (part.Parent.As<ParentPart>()?.CachedPath.Contains(part.ContentItem.ContentItemId[..8]) ?? false)
        {
            context.Fail(S["The assigned parent would cause a cycle."], nameof(part.ParentContentItemId));
        }

        return Task.CompletedTask;
    }

    private async Task ConfigureHierarchyAsync(ParentPart part)
    {
        if (!string.IsNullOrWhiteSpace(part.ParentContentItemId))
        {
            part.Parent = await _contentManager.GetAsync(part.ParentContentItemId);
            part.CachedPath = await _contentHierarchyService.GenerateCachedPathAsync(part.Parent);
            part.Level = part.CachedPath?.Count(c => c == '/');
        }
    }
}
