// <copyright file="WorkspaceStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The collaboration integrations as one member sees them.</summary>
public sealed record WorkspaceStatusDto
{
    /// <summary>Gets the workspaces of the company.</summary>
    public IReadOnlyList<WorkspaceIntegrationDto> Integrations { get; init; } = [];

    /// <summary>Gets the linked accounts of the member.</summary>
    public IReadOnlyList<WorkspaceIdentityDto> Identities { get; init; } = [];

    /// <summary>Gets the bound calendars of the member.</summary>
    public IReadOnlyList<CalendarBindingDto> CalendarBindings { get; init; } = [];

    /// <summary>Gets the availability by platform.</summary>
    public IReadOnlyDictionary<string, WorkspacePlatformStatusDto> Platforms { get; init; } = new Dictionary<string, WorkspacePlatformStatusDto>(StringComparer.Ordinal);
}
