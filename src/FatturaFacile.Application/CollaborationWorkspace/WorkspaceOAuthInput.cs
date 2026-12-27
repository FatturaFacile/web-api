// <copyright file="WorkspaceOAuthInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The body of the consent routes.</summary>
public sealed record WorkspaceOAuthInput
{
    /// <summary>Gets the purpose: workspace (default) or identity.</summary>
    public string? Purpose { get; init; }

    /// <summary>Gets the authorisation code; only the callback needs it.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the state; only the callback needs it.</summary>
    public string? State { get; init; }
}
