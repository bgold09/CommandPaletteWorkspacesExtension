// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace WorkspacesExtension;

internal sealed class WorkspaceService
{
    private static readonly string WorkspacesFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Microsoft",
        "PowerToys",
        "Workspaces",
        "workspaces.json");

    private static readonly string LauncherPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PowerToys",
        "PowerToys.WorkspacesLauncher.exe");

    public Workspace[] LoadWorkspaces()
    {
        try
        {
            if (!File.Exists(WorkspacesFilePath))
            {
                return [];
            }

            string json = File.ReadAllText(WorkspacesFilePath);
            var workspacesData = JsonSerializer.Deserialize<WorkspacesData>(json);
            
            return workspacesData?.Workspaces ?? [];
        }
        catch (Exception)
        {
            // If there's any error reading or parsing the file, return empty array
            return [];
        }
    }

    public bool LaunchWorkspace(string workspaceId, out string errorMessage)
    {
        errorMessage = string.Empty;

        try
        {
            if (!File.Exists(LauncherPath))
            {
                errorMessage = $"PowerToys Workspaces Launcher not found at: {LauncherPath}";
                return false;
            }

            var processStartInfo = new ProcessStartInfo
            {
                FileName = LauncherPath,
                Arguments = $"{workspaceId} 1",
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var process = Process.Start(processStartInfo);
            if (process == null)
            {
                errorMessage = "Failed to start PowerToys Workspaces Launcher";
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            errorMessage = $"Error launching workspace: {ex.Message}";
            return false;
        }
    }
}
