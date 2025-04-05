using OrchardCore.Cms.ContentTree.Indexers;
using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.ContentManagement.Metadata;
using OrchardCore.ContentManagement.Metadata.Settings;
using OrchardCore.ContentManagement.Records;
using OrchardCore.Data.Migration;
using YesSql.Sql;

namespace OrchardCore.Cms.ContentTree;

public class Migrations : DataMigration
{
    private readonly IContentDefinitionManager _contentDefinitionManager;

    public Migrations(IContentDefinitionManager contentDefinitionManager) => _contentDefinitionManager = contentDefinitionManager;

    public async Task<int> CreateAsync()
    {
        await AddParentContentPartAsync();
        await AddParentContentPartIndexAsync();

        return 1;
    }

    private Task AddParentContentPartAsync() =>
        _contentDefinitionManager.AlterPartDefinitionAsync($"{nameof(ParentPart)}", builder => builder
            .Attachable()
            .WithDescription($"Provides a {nameof(ParentPart)} for your content item."));

#pragma warning disable IDE0079 // Remove unnecessary suppression
#pragma warning disable S103 // Lines should not be too long
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S1192:String literals should not be duplicated", Justification = "It's a migration, doesn't have to be pretty.")]
#pragma warning restore S103 // Lines should not be too long
#pragma warning restore IDE0079 // Remove unnecessary suppression
    private async Task AddParentContentPartIndexAsync()
    {
        await SchemaBuilder.CreateMapIndexTableAsync<ContentItemWithParentPartIndex>(table => table
            .Column<string>("ContentItemId", c => c.WithLength(26))
            .Column<string>("ContentItemVersionId", c => c.WithLength(26))
            .Column<bool>("Latest")
            .Column<bool>("Published")
            .Column<string>("ContentType", column => column.WithLength(ContentItemIndex.MaxContentTypeSize))
            .Column<DateTime>("ModifiedUtc", column => column.Nullable())
            .Column<DateTime>("PublishedUtc", column => column.Nullable())
            .Column<DateTime>("CreatedUtc", column => column.Nullable())
            .Column<string>("Owner", column => column.Nullable().WithLength(ContentItemIndex.MaxOwnerSize))
            .Column<string>("Author", column => column.Nullable().WithLength(ContentItemIndex.MaxAuthorSize))
            .Column<string>("DisplayText", column => column.Nullable().WithLength(ContentItemIndex.MaxDisplayTextSize))
            .Column<string>("ParentContentPartParentContentId", c => c.WithLength(26))
            .Column<string>("CachedPath", column => column.Nullable().WithLength(ContentItemWithParentPartIndex.MaxCachedPathSize))
            .Column<int>("Level", column => column.Nullable())
        );

        await SchemaBuilder.AlterIndexTableAsync<ContentItemWithParentPartIndex>(table => table
            .CreateIndex(
                $"IDX_{nameof(ContentItemWithParentPartIndex)}_DocumentId",
                "DocumentId",
                "ContentItemId",
                "ContentItemVersionId",
                "Published",
                "Latest")
        );

        await SchemaBuilder.AlterIndexTableAsync<ContentItemWithParentPartIndex>(table => table
            .CreateIndex(
                $"IDX_{nameof(ContentItemWithParentPartIndex)}_DocumentId_ContentType",
                "DocumentId",
                "ContentType",
                "CreatedUtc",
                "ModifiedUtc",
                "PublishedUtc",
                "Published",
                "Latest")
        );

        await SchemaBuilder.AlterIndexTableAsync<ContentItemWithParentPartIndex>(table => table
            .CreateIndex(
                $"IDX_{nameof(ContentItemWithParentPartIndex)}_DocumentId_Owner",
                "DocumentId",
                "Owner",
                "Published",
                "Latest")
        );

        await SchemaBuilder.AlterIndexTableAsync<ContentItemWithParentPartIndex>(table => table
            .CreateIndex(
                $"IDX_{nameof(ContentItemWithParentPartIndex)}_DocumentId_Author",
                "DocumentId",
                "Author",
                "Published",
                "Latest")
        );

        await SchemaBuilder.AlterIndexTableAsync<ContentItemWithParentPartIndex>(table => table
            .CreateIndex(
                $"IDX_{nameof(ContentItemWithParentPartIndex)}_DocumentId_DisplayText",
                "DocumentId",
                "DisplayText",
                "Published",
                "Latest")
        );
    }
}
