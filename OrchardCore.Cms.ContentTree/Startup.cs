using Fluid;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OrchardCore.Cms.ContentTree.Drivers;
using OrchardCore.Cms.ContentTree.Handlers;
using OrchardCore.Cms.ContentTree.Indexers;
using OrchardCore.Cms.ContentTree.Models;
using OrchardCore.Cms.ContentTree.Services;
using OrchardCore.Cms.ContentTree.Settings;
using OrchardCore.Cms.ContentTree.ViewModels;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentTypes.Editors;
using OrchardCore.Data.Migration;
using OrchardCore.Modules;
using OrchardCore.Navigation;
using OrchardCore.ResourceManagement;
using OrchardCore.Security.Permissions;
using YesSql.Indexes;

namespace OrchardCore.Cms.ContentTree;

public sealed class Startup : StartupBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.Configure<TemplateOptions>(o => o.MemberAccessStrategy.Register<ParentPartViewModel>());

        services.AddContentPart<ParentPart>()
            .UseDisplayDriver<ParentContentPartDisplayDriver>()
            .AddHandler<ParentPartHandler>();

        services.AddScoped<IContentTypePartDefinitionDisplayDriver, ParentPartSettingsDisplayDriver>();
        services.AddDataMigration<Migrations>();
        services.AddSingleton<IIndexProvider, ContentItemWithParentPartIndexProvider>();
        services.AddScoped<ContentHierarchyService>();
        services.AddScoped<IPermissionProvider, Permissions>();
        services.AddScoped<INavigationProvider, AdminMenu>();
        services.AddTransient<IConfigureOptions<ResourceManagementOptions>, ResourceManagementOptionsConfiguration>();
    }

    public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IServiceProvider serviceProvider)
    {
        routes.MapAreaControllerRoute(
            name: "ContentTreeAdmin",
            areaName: "OrchardCore.Cms.ContentTree",
            pattern: "ContentTree/{action=Index}/{id?}",
            defaults: new { controller = "ContentTreeAdmin" }
        );
        routes.MapAreaControllerRoute(
            name: "HierarchyDetail",
            areaName: "OrchardCore.Cms.ContentTree",
            pattern: "Hierarchy/Detail/{id?}",
            defaults: new { controller = "HierarchyDetail", action = "Index" }
        );

        routes.MapAreaControllerRoute(
            name: "HierarchyNewPage",
            areaName: "OrchardCore.Cms.ContentTree",
            pattern: "Hierarchy/NewPage",
            defaults: new { controller = "HierarchyNewPage", action = "Index" }
        );

        routes.MapAreaControllerRoute(
            name: "HierarchyBulkActions",
            areaName: "OrchardCore.Cms.ContentTree",
            pattern: "Hierarchy/BulkActions",
            defaults: new { controller = "HierarchyBulkActions", action = "Index" }
        );
    }
}
