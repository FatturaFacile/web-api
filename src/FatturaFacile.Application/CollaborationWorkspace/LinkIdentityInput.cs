// <copyright file="LinkIdentityInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The body of the personal account link.</summary>
public sealed record LinkIdentityInput
{
    /// <summary>Gets the platform: teams, slack, google or a platform value.</summary>
    public string? Platform { get; init; }

    /// <summary>Gets the authorisation code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the state.</summary>
    public string? State { get; init; }
}
