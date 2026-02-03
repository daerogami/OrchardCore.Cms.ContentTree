# OrchardCore.Cms.ContentTree

> **Warning**
> This module is a work-in-progress and is currently non-functional. It is not ready for production use.

A hierarchical content tree management module for [Orchard Core CMS](https://github.com/OrchardCMS/OrchardCore). This module enables organizing content items in parent-child relationships and provides a visual tree interface for managing content hierarchies.

## Features

- **Hierarchical Content Organization** - Create parent-child relationships between content items with unlimited nesting depth
- **Visual Tree Interface** - Browse and manage content through an intuitive tree view powered by jsTree
- **ParentPart Content Part** - Attach to any content type to enable hierarchy support
- **Integrated Content Editing** - Edit content directly within the tree navigation interface
- **Efficient Querying** - Cached paths and custom indexing for performant hierarchy queries
- **Cycle Prevention** - Built-in validation prevents circular references in the content tree

## Requirements

- Orchard Core 2.1.5 or later
- .NET 8.0

## Installation

### NuGet Package

```bash
dotnet add package OrchardCore.Cms.ContentTree
```

### Manual Installation

1. Clone or download this repository
2. Add the project to your Orchard Core solution
3. Reference the project from your web application

## Usage

### Enable the Module

1. Navigate to the Orchard Core admin dashboard
2. Go to **Configuration** → **Features**
3. Search for "Content Tree" and enable the module

### Add Hierarchy Support to Content Types

1. Go to **Content** → **Content Definition** → **Content Types**
2. Edit the content type you want to organize hierarchically
3. Add the **Parent Part** to the content type
4. Configure the part settings as needed

### Manage Content Hierarchy

1. Navigate to **Content** → **Hierarchy** in the admin menu
2. Use the tree view to browse and organize content
3. Create new content items or edit existing ones directly from the tree interface

### Permissions

The module adds a "Manage Hierarchy Content" permission that controls access to the hierarchy admin interface.

## License

This project is licensed under the BSD 3-Clause License - see the [LICENSE](LICENSE) file for details.

This license was chosen to maintain consistency with the [Orchard Core](https://github.com/OrchardCMS/OrchardCore) project.
