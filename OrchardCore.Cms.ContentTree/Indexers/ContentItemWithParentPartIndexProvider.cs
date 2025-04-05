using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Records;
using YesSql.Indexes;

namespace OrchardCore.Cms.ContentTree.Indexers;

// TODO: I would prefer to extend the existing ContentItemIndex and reuse the existing provider, but I am not sure if that is possible
public class ContentItemWithParentPartIndex : ContentItemIndex
{
    public const int MaxCachedPathSize = 255;

    public required string? ParentContentPartParentContentId { get; init; }
    public required string? CachedPath { get; init; }
    public required int? Level { get; init; }
}

public class ContentItemWithParentPartIndexProvider : IndexProvider<ContentItem>
{
    // TODO: might want to only create an index for unique ContentItemIds because the hierarchy doesn't care about versions
    public override void Describe(DescribeContext<ContentItem> context) =>
        context
        .For<ContentItemWithParentPartIndex>()
        .When(contentItem => contentItem.As<ParentPart>() != null)
        .Map(contentItem =>
        {
            var parentContentPart = contentItem.As<ParentPart>();
            var contentItemWithParentPartIndex = new ContentItemWithParentPartIndex
            {
                Latest = contentItem.Latest,
                Published = contentItem.Published,
                ContentType = contentItem.ContentType,
                ContentItemId = contentItem.ContentItemId,
                ContentItemVersionId = contentItem.ContentItemVersionId,
                ModifiedUtc = contentItem.ModifiedUtc,
                PublishedUtc = contentItem.PublishedUtc,
                CreatedUtc = contentItem.CreatedUtc,
                Owner = contentItem.Owner,
                Author = contentItem.Author,
                DisplayText = contentItem.DisplayText,
                ParentContentPartParentContentId = parentContentPart.ParentContentItemId,
                CachedPath = parentContentPart.CachedPath,
                Level = parentContentPart.Level,
            };

            if (contentItemWithParentPartIndex.ContentType?.Length > ContentItemIndex.MaxContentTypeSize)
            {
                contentItemWithParentPartIndex.ContentType = contentItem.ContentType[..ContentItemIndex.MaxContentTypeSize];
            }

            if (contentItemWithParentPartIndex.Owner?.Length > ContentItemIndex.MaxOwnerSize)
            {
                contentItemWithParentPartIndex.Owner = contentItem.Owner[..ContentItemIndex.MaxOwnerSize];
            }

            if (contentItemWithParentPartIndex.Author?.Length > ContentItemIndex.MaxAuthorSize)
            {
                contentItemWithParentPartIndex.Author = contentItem.Author[..ContentItemIndex.MaxAuthorSize];
            }

            if (contentItemWithParentPartIndex.DisplayText?.Length > ContentItemIndex.MaxDisplayTextSize)
            {
                contentItemWithParentPartIndex.DisplayText = contentItem.DisplayText[..ContentItemIndex.MaxDisplayTextSize];
            }

            return contentItemWithParentPartIndex;
        });
}
