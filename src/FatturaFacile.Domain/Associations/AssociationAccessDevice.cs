// <copyright file="AssociationAccessDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A QR or badge reader device authenticated by key and secret ("assoc_access_devices").
/// </summary>
public sealed class AssociationAccessDevice : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the access area identifier.</summary>
    public Guid AreaId { get; set; }

    /// <summary>Gets or sets the device name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the unique public device key.</summary>
    public string DeviceKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 hex digest of the device secret.</summary>
    public string SecretHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the default scan direction ("in" or "out").</summary>
    public string Direction { get; set; } = "in";

    /// <summary>Gets or sets a value indicating whether the device is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets when the device last verified a credential.</summary>
    public DateTime? LastSeenAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
