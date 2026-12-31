// <copyright file="WorkspaceUserIdentity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>The verified link of a member with an account of a platform (table "collaboration_user_identities").</summary>
public sealed class WorkspaceUserIdentity : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest external user identifier.</summary>
    public const int ExternalUserIdMaxLength = 160;

    /// <summary>The longest e-mail address.</summary>
    public const int EmailMaxLength = 255;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the platform (<see cref="WorkspacePlatforms"/>).</summary>
    public string PlatformType { get; set; } = string.Empty;

    /// <summary>Gets or sets the account on the platform.</summary>
    public string ExternalUserId { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the account.</summary>
    public string? ExternalEmail { get; set; }

    /// <summary>Gets or sets the protected delegated tokens; never serialised.</summary>
    public string? ProtectedTokens { get; set; }

    /// <summary>Gets or sets a value indicating whether the calendar of the account can be reached offline.</summary>
    public bool HasCalendarAccess { get; set; }

    /// <summary>Gets or sets when the provider vouched for the account.</summary>
    public DateTime? VerifiedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
