using Microsoft.Extensions.Options;
using OrchardCore.ResourceManagement;

namespace OrchardCore.Cms.ContentTree;

public class ResourceManagementOptionsConfiguration : IConfigureOptions<ResourceManagementOptions>
{
    private static ResourceManifest _manifest;

    static ResourceManagementOptionsConfiguration()
    {
        _manifest = new ResourceManifest();

        _manifest
            .DefineScript("jsTree")
            .SetDependencies("jQuery")
            .SetUrl("https://cdnjs.cloudflare.com/ajax/libs/jstree/3.3.17/jstree.min.js")
            .SetCdn("https://cdnjs.cloudflare.com/ajax/libs/jstree/3.3.17/jstree.min.js")
            .SetVersion("3.3.17");

        _manifest
            .DefineStyle("jsTree")
            .SetUrl("https://cdnjs.cloudflare.com/ajax/libs/jstree/3.3.17/themes/default/style.min.css")
            .SetCdn("https://cdnjs.cloudflare.com/ajax/libs/jstree/3.3.17/themes/default/style.min.css")
            .SetVersion("3.3.17");

        _manifest
            .DefineStyle("jsTree-dark")
            .SetUrl("https://cdnjs.cloudflare.com/ajax/libs/jstree/3.3.17/themes/default-dark/style.min.css")
            .SetCdn("https://cdnjs.cloudflare.com/ajax/libs/jstree/3.3.17/themes/default-dark/style.min.css")
            .SetVersion("3.3.17");

        _manifest
            .DefineScript("Select2")
            .SetDependencies("jQuery")
            .SetUrl("https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js")
            .SetCdn("https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js")
            .SetVersion("4.0.13");

        _manifest
            .DefineStyle("Select2")
            .SetUrl("https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css")
            .SetCdn("https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css")
            .SetVersion("4.0.13");
    }

    public void Configure(ResourceManagementOptions options) => options.ResourceManifests.Add(_manifest);
}
