// <copyright file="SelfBillingRunLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A line of a billing run, copied from one source record.</summary>
public sealed class SelfBillingRunLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the position.</summary>
    public int LineNumber { get; set; }

    /// <summary>Gets or sets the kind of source.</summary>
    public string SourceKind { get; set; } = string.Empty;

    /// <summary>Gets or sets the source record.</summary>
    public Guid SourceId { get; set; }

    /// <summary>Gets or sets the document of the source.</summary>
    public Guid? SourceHeaderId { get; set; }

    /// <summary>Gets or sets the number of the source document.</summary>
    public string? SourceReference { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit.</summary>
    public string? Uom { get; set; }

    /// <summary>Gets or sets the unit price.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the VAT nature.</summary>
    public string? VatNature { get; set; }

    /// <summary>Gets or sets the day of performance.</summary>
    public DateOnly PerformanceDate { get; set; }

    /// <summary>Assigns the company.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
