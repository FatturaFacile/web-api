// <copyright file="SelfInvoiceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Esterometro;

/// <summary>A line of a self-invoice, table "self_invoice_lines" (Laravel "SelfInvoiceLine").</summary>
public sealed class SelfInvoiceLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the self-invoice.</summary>
    public Guid SelfInvoiceId { get; set; }

    /// <summary>Gets or sets the line of the supplier invoice it comes from.</summary>
    public Guid? PassiveInvoiceLineId { get; set; }

    /// <summary>Gets or sets the position of the line.</summary>
    public int LineNumber { get; set; } = 1;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the transaction nature, see <see cref="TransactionNatures"/>.</summary>
    public string TransactionNature { get; set; } = TransactionNatures.Services;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; } = 1m;

    /// <summary>Gets or sets the unit price in the currency of the supplier invoice.</summary>
    public decimal UnitPriceOriginal { get; set; }

    /// <summary>Gets or sets the unit price in euro.</summary>
    public decimal UnitPriceEur { get; set; }

    /// <summary>Gets or sets the taxable amount in the currency of the supplier invoice.</summary>
    public decimal TaxableAmountOriginal { get; set; }

    /// <summary>Gets or sets the taxable amount in euro.</summary>
    public decimal TaxableAmountEur { get; set; }

    /// <summary>Gets or sets the VAT nature of the line of the supplier invoice.</summary>
    public string? SourceVatNature { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal VatRate { get; set; } = 22m;

    /// <summary>Gets or sets the VAT nature of a line without VAT.</summary>
    public string? VatNature { get; set; }

    /// <summary>Gets or sets the VAT in euro.</summary>
    public decimal VatAmountEur { get; set; }

    /// <summary>Gets or sets the percentage of the VAT that can be deducted.</summary>
    public decimal DeductibilityPercent { get; set; } = 100m;

    /// <summary>Gets or sets the VAT that can be deducted, in euro.</summary>
    public decimal DeductibleVatEur { get; set; }

    /// <summary>Gets or sets the VAT that cannot be deducted, in euro.</summary>
    public decimal NonDeductibleVatEur { get; set; }

    /// <summary>Gets or sets the cost account.</summary>
    public Guid? CostAccountId { get; set; }

    /// <summary>Gets or sets the normative reference.</summary>
    public string? NormativeReference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
