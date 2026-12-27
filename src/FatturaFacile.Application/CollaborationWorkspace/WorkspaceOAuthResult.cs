// <copyright file="WorkspaceOAuthResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What a redeemed code turned into, once the provider vouched for it.</summary>
public sealed record WorkspaceOAuthResult
{
    /// <summary>Gets the tenant, team or domain.</summary>
    public string WorkspaceId { get; init; } = string.Empty;

    /// <summary>Gets the name of the workspace.</summary>
    public string? WorkspaceName { get; init; }

    /// <summary>Gets the bot user.</summary>
    public string? BotUserId { get; init; }

    /// <summary>Gets the account of the person.</summary>
    public string? ExternalUserId { get; init; }

    /// <summary>Gets the address of the person.</summary>
    public string? ExternalEmail { get; init; }

    /// <summary>Gets the secrets of the workspace connection.</summary>
    public IReadOnlyDictionary<string, string> WorkspaceTokens { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the delegated tokens of the person.</summary>
    public IReadOnlyDictionary<string, string> UserTokens { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
