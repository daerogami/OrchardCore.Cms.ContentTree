using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.Cms.ContentTree.Services;
using OrchardCore.Cms.ContentTree.Settings;
using OrchardCore.Cms.ContentTree.ViewModels;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.ContentManagement.Metadata.Models;
using OrchardCore.DisplayManagement.Views;

namespace OrchardCore.Cms.ContentTree.Drivers;

public sealed class ParentContentPartDisplayDriver : ContentPartDisplayDriver<ParentPart>
{
    private readonly ContentHierarchyService _contentHierarchyService;

    internal readonly IStringLocalizer S;

    public ParentContentPartDisplayDriver(ContentHierarchyService contentHierarchyService, IStringLocalizer<ParentContentPartDisplayDriver> localizer)
    {
        _contentHierarchyService = contentHierarchyService;
        S = localizer;
    }

    public override IDisplayResult Display(ParentPart part, BuildPartDisplayContext context) =>
        Initialize<ParentPartViewModel>(GetDisplayShapeType(context), m => BuildViewModel(m, part, context))
            .Location("Detail", "Content:10")
            .Location("Summary", "Content:10");

    public override IDisplayResult Edit(ParentPart part, BuildPartEditorContext context) =>
        Initialize<ParentPartViewModel>(GetEditorShapeType(context), async model =>
        {
            model.ParentPart = part;
            model.ContentItem = part.ContentItem;
            var recentOrphans = await _contentHierarchyService.SearchAsync(string.Empty);
            model.RecentContentItems = recentOrphans.Select(c => new SelectListItem
            {
                Text = c.DisplayText,
                Value = c.ContentItemId,
                Selected = c.ContentItemId == part.ParentContentItemId,
            });
            model.ParentContentItemId = part.ParentContentItemId ?? string.Empty;
            model.Settings = context.TypePartDefinition.GetSettings<ParentPartSettings>();
        });

    public override async Task<IDisplayResult> UpdateAsync(ParentPart model, UpdatePartEditorContext context)
    {
        var viewModel = new ParentPartViewModel();

        await context.Updater.TryUpdateModelAsync(viewModel, Prefix);

        var partName = context.TypePartDefinition.DisplayName();
        if (model.ParentContentItemId == model.ContentItem.ContentItemId)
        {
            context.Updater.ModelState.AddModelError(nameof(viewModel.ParentContentItemId), S["{0} cannot point to itself.", partName]);
        }
        else
        {
            model.ParentContentItemId = viewModel.ParentContentItemId;
        }

        return await EditAsync(model, context);
    }

    private static void BuildViewModel(ParentPartViewModel model, ParentPart part, BuildPartDisplayContext context)
    {
        var settings = context.TypePartDefinition.GetSettings<ParentPartSettings>();

        model.ContentItem = part.ContentItem;
        model.ParentPart = part;
        model.Settings = settings;
    }
}
