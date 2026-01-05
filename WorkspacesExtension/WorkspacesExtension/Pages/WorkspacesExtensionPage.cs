// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace WorkspacesExtension;

internal sealed partial class WorkspacesExtensionPage : ListPage
{
    private readonly WorkspaceService _workspaceService = new();

    public WorkspacesExtensionPage()
    {
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Workspaces";
        Name = "Open";
    }

    public override IListItem[] GetItems()
    {
        var workspaces = _workspaceService.LoadWorkspaces();
        
        if (workspaces.Length == 0)
        {
            return [
                new ListItem(new NoOpCommand()) { Title = "No workspaces found" }
            ];
        }

        var items = new IListItem[workspaces.Length];
        for (int i = 0; i < workspaces.Length; i++)
        {
            var workspace = workspaces[i];
            items[i] = new ListItem(new LaunchWorkspaceCommand(_workspaceService, workspace.Id, workspace.Name))
            {
                Title = workspace.Name,
                Subtitle = workspace.Id
            };
        }

        return items;
    }
}
