// <copyright file="AssociationLex398Entry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// An entry of the simplified register of commercial income kept under Law 398/1991 ("assoc_lex398_entries").
/// Append-only: corrections are further entries.
/// </summary>
public sealed class AssociationLex398Entry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Source of an entry recorded by hand.</summary>
    public const string ManualSource = "manual";

    /// <summary>Source of an entry copied from a posted invoice.</summary>
    public const string InvoiceSource = "invoice";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the date of the entry.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the number of the document.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the counterparty.</summary>
    public string? Counterparty { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the taxable amount.</summary>
    public decimal TaxableAmount { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal? VatRate { get; set; }

    /// <summary>Gets or sets the VAT amount.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the total.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets where the entry comes from ("manual" or "invoice").</summary>
    public string SourceType { get; set; } = ManualSource;

    /// <summary>Gets or sets the source document.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets who recorded it.</summary>
    public Guid? RecordedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
