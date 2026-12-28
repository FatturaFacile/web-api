// <copyright file="CommercialDocumentLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>A line of a commercial document (table "commercial_document_lines").</summary>
public sealed class CommercialDocumentLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document.</summary>
    public Guid CommercialDocumentId { get; set; }

    /// <summary>Gets or sets the sale line a void or return line corrects.</summary>
    public Guid? SourceLineId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit price without VAT.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the VAT rate in percent.</summary>
    public decimal TaxRate { get; set; }

    /// <summary>Gets or sets the VAT nature, when no VAT is charged.</summary>
    public string? VatNature { get; set; }

    /// <summary>Gets or sets the amount without VAT.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the VAT amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the amount with VAT.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the position in the document.</summary>
    public int Position { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
