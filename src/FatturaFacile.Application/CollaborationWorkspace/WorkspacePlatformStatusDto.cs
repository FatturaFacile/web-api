// <copyright file="WorkspacePlatformStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Whether a platform is available on the installation.</summary>
public sealed record WorkspacePlatformStatusDto
{
    /// <summary>Gets a value indicating whether an application is configured.</summary>
    public bool Configured { get; init; }
}
