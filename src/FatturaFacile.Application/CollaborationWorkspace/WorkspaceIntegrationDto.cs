// <copyright file="WorkspaceIntegrationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A connected workspace; the tokens are never shown.</summary>
public sealed record WorkspaceIntegrationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the platform.</summary>
    public string PlatformType { get; init; } = string.Empty;

    /// <summary>Gets the tenant, team or domain.</summary>
    public string ExternalTenantOrWorkspaceId { get; init; } = string.Empty;

    /// <summary>Gets the name of the workspace.</summary>
    public string? ExternalWorkspaceName { get; init; }

    /// <summary>Gets the channel of the alerts.</summary>
    public string? DefaultAlertsChannelId { get; init; }

    /// <summary>Gets the bot user.</summary>
    public string? BotUserId { get; init; }

    /// <summary>Gets a value indicating whether it is on.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether tokens are stored.</summary>
    public bool HasCredentials { get; init; }

    /// <summary>Gets who connected it.</summary>
    public Guid? ConnectedByUserId { get; init; }

    /// <summary>Gets when it was last checked.</summary>
    public DateTime? LastHealthCheckAt { get; init; }

    /// <summary>Gets healthy or failing.</summary>
    public string? LastHealthStatus { get; init; }

    /// <summary>Gets why the check failed.</summary>
    public string? LastHealthError { get; init; }

    /// <summary>Gets when it was connected.</summary>
    public DateTime? CreatedAt { get; init; }
}
