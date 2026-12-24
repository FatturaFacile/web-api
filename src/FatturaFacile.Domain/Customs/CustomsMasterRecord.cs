// <copyright file="CustomsMasterRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>
/// A row of a customs code table ("customs_master_records", one table per <see cref="DataType"/>). A row without a tenant
/// is generic and read-only; a company row overrides the generic row with the same code.
/// </summary>
public sealed class CustomsMasterRecord : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code table, see <see cref="CustomsMasterDataTypes"/>.</summary>
    public string DataType { get; set; } = string.Empty;

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the tariff number a statistical key belongs to.</summary>
    public string? TariffCode { get; set; }

    /// <summary>Gets or sets the German name.</summary>
    public string? NameDe { get; set; }

    /// <summary>Gets or sets the French name.</summary>
    public string? NameFr { get; set; }

    /// <summary>Gets or sets the Italian name.</summary>
    public string? NameIt { get; set; }

    /// <summary>Gets or sets the English name.</summary>
    public string? NameEn { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the code can be used.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets where the row comes from.</summary>
    public string? Source { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
