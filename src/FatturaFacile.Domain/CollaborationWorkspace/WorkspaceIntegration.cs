// <copyright file="WorkspaceIntegration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>
/// A connected Teams tenant, Slack workspace or Google Workspace domain of a company
/// (table "collaboration_workspace_integrations").
/// </summary>
public sealed class WorkspaceIntegration : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest external identifier (workspace, channel, bot).</summary>
    public const int ExternalIdMaxLength = 120;

    /// <summary>The longest workspace name.</summary>
    public const int NameMaxLength = 200;

    /// <summary>The longest health status.</summary>
    public const int HealthStatusMaxLength = 20;

    /// <summary>The longest health error kept.</summary>
    public const int HealthErrorMaxLength = 500;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the platform (<see cref="WorkspacePlatforms"/>).</summary>
    public string PlatformType { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the tenant, team or domain on the platform.</summary>
    public string ExternalWorkspaceId { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the workspace.</summary>
    public string? ExternalWorkspaceName { get; set; }

    /// <summary>Gets or sets the protected token set; never serialised.</summary>
    public string? ProtectedTokens { get; set; }

    /// <summary>Gets or sets the channel of the company alerts.</summary>
    public string? DefaultAlertsChannelId { get; set; }

    /// <summary>Gets or sets the bot user.</summary>
    public string? BotUserId { get; set; }

    /// <summary>Gets or sets a value indicating whether the integration is on.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets who connected it.</summary>
    public Guid? ConnectedByUserId { get; set; }

    /// <summary>Gets or sets when the credentials were last checked.</summary>
    public DateTime? LastHealthCheckAt { get; set; }

    /// <summary>Gets or sets the result of the last check: healthy or failing.</summary>
    public string? LastHealthStatus { get; set; }

    /// <summary>Gets or sets why the last check failed.</summary>
    public string? LastHealthError { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
