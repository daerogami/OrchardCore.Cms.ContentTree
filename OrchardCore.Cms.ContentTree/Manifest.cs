using OrchardCore.Modules.Manifest;

[assembly: Module(
    Name = "Content Tree",
    Author = "Daerogami",
    Website = "https://github.com/daerogami",
    Version = "0.0.1",
    Description = "Adds a content tree for managing content in a hierarchy",
    Dependencies = new[] { "OrchardCore.ContentManagement", "OrchardCore.Admin", "OrchardCore.Contents" },
    Category = "Content Management"
)]
