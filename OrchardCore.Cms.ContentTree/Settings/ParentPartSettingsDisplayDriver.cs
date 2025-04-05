using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.ContentManagement.Metadata.Models;
using OrchardCore.ContentTypes.Editors;
using OrchardCore.DisplayManagement.Handlers;
using OrchardCore.DisplayManagement.Views;

namespace OrchardCore.Cms.ContentTree.Settings;

public sealed class ParentPartSettingsDisplayDriver : ContentTypePartDefinitionDisplayDriver<ParentPart>
{
    public override IDisplayResult? Edit(ContentTypePartDefinition contentTypePartDefinition, BuildEditorContext context)
    {
        if (!string.Equals(nameof(ParentPart), contentTypePartDefinition.PartDefinition.Name, StringComparison.Ordinal))
        {
            return null;
        }

        return Initialize<ParentPartSettingsViewModel>("ParentPartSettings_Edit", model =>
        {
            var settings = contentTypePartDefinition.GetSettings<ParentPartSettings>();

            model.Show = settings.Show;
            model.ParentPartSettings = settings;
        }).Location("Content");
    }

    public override async Task<IDisplayResult?> UpdateAsync(
        ContentTypePartDefinition contentTypePartDefinition,
        UpdateTypePartEditorContext context)
    {
        var model = new ParentPartSettingsViewModel();

        await context.Updater.TryUpdateModelAsync(model, Prefix, m => m.Show);

        context.Builder.WithSettings(new ParentPartSettings { Show = model.Show });

        return await EditAsync(contentTypePartDefinition, context);
    }
}
