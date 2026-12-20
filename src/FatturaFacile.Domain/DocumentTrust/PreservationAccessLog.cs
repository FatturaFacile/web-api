// <copyright file="PreservationAccessLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>A line of the access log of the preservation archive: who looked at what and when.</summary>
public sealed class PreservationAccessLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the package the access was about.</summary>
    public Guid? PackageId { get; set; }

    /// <summary>Gets or sets who acted.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the action, such as search.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the address the request came from.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets what was asked, as a JSON object.</summary>
    public string DetailsJson { get; set; } = "{}";

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
