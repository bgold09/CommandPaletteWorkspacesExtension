// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Windows.UI.Popups;

namespace WorkspacesExtension;

internal sealed class LaunchWorkspaceCommand : InvokableCommand
{
    private readonly WorkspaceService _workspaceService;
    private readonly string _workspaceId;
    private readonly string _workspaceName;

    public LaunchWorkspaceCommand(WorkspaceService workspaceService, string workspaceId, string workspaceName)
    {
        _workspaceService = workspaceService;
        _workspaceId = workspaceId;
        _workspaceName = workspaceName;
    }

    public override ICommandResult Invoke()
    {
        bool success = _workspaceService.LaunchWorkspace(_workspaceId, out string errorMessage);
        
        if (!success)
        {
            // Show error dialog asynchronously without awaiting (fire-and-forget)
            _ = ShowErrorAsync(errorMessage);
            return CommandResult.KeepOpen();
        }

        // Successfully launched, close the command palette
        return CommandResult.KeepOpen();
    }

    private async System.Threading.Tasks.Task ShowErrorAsync(string errorMessage)
    {
        try
        {
            var dialog = new MessageDialog(errorMessage, $"Failed to launch workspace: {_workspaceName}");
            await dialog.ShowAsync();
        }
        catch
        {
            // Silently fail if dialog cannot be shown
        }
    }
}
