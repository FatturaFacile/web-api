// <copyright file="OAuthCompletionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What a finished consent produced.</summary>
public sealed record OAuthCompletionDto
{
    /// <summary>Gets workspace or identity.</summary>
    public string Purpose { get; init; } = string.Empty;

    /// <summary>Gets the connected workspace.</summary>
    public WorkspaceIntegrationDto? Integration { get; init; }

    /// <summary>Gets the linked account.</summary>
    public WorkspaceIdentityDto? Identity { get; init; }
}
