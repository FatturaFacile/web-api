// <copyright file="AdrDriverCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>The ADR training certificate of a driver.</summary>
public sealed class AdrDriverCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the driver name.</summary>
    public string DriverName { get; set; } = string.Empty;

    /// <summary>Gets or sets the certificate number.</summary>
    public string CfpAdrNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the covered classes (base, tank, * or a class digit).</summary>
    public IList<string> CfpAdrClasses { get; set; } = [];

    /// <summary>Gets or sets the expiry date.</summary>
    public DateOnly CfpAdrExpiryDate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
