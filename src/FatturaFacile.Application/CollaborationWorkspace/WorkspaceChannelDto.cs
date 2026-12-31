// <copyright file="WorkspaceChannelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A channel that can receive the alerts.</summary>
public sealed record WorkspaceChannelDto
{
    /// <summary>Gets the identifier on the platform.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;
}
