// <copyright file="SupplierPortalUser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>An account of a person of a supplier on the supplier portal.</summary>
public sealed class SupplierPortalUser : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the lower-case sign-in address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the upper-case address used for lookups.</summary>
    public string NormalizedEmail { get; set; } = string.Empty;

    /// <summary>Gets or sets the role inside the supplier organization.</summary>
    public string OrgRole { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the preferred language.</summary>
    public string? Locale { get; set; }

    /// <summary>Gets or sets the invitation time.</summary>
    public DateTime? InvitedAt { get; set; }

    /// <summary>Gets or sets the suspension time.</summary>
    public DateTime? SuspendedAt { get; set; }

    /// <summary>Gets or sets the last sign-in time.</summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>Gets or sets the last sign-in address.</summary>
    public string? LastLoginIp { get; set; }

    /// <summary>Gets or sets a value indicating whether a second factor is asked at sign-in.</summary>
    public bool TwoFactorEnabled { get; set; }

    /// <summary>Gets or sets the second factor method, "totp" or "email".</summary>
    public string? TwoFactorMethod { get; set; }

    /// <summary>Gets or sets the encrypted authenticator secret.</summary>
    public string? TwoFactorSecret { get; set; }

    /// <summary>Gets or sets the encrypted secret of a setup that was not confirmed yet.</summary>
    public string? TwoFactorPendingSecret { get; set; }

    /// <summary>Gets or sets the time step of the last authenticator code used, so a code works once.</summary>
    public long? TwoFactorLastStep { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
