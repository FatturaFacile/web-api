// <copyright file="WithholdingSettlementLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A line of a withholding settlement (table "withholding_settlement_lines"): the tax withheld on one supplier payment for one
/// withholding of the invoice.
/// </summary>
public sealed class WithholdingSettlementLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the invoice number.
    /// </summary>
    public const int InvoiceNumberMaxLength = 255;

    /// <summary>
    /// The maximum length of the withholding type, the reason and the F24 tax code.
    /// </summary>
    public const int CodeMaxLength = 10;

    /// <summary>
    /// Initializes a new instance of the <see cref="WithholdingSettlementLine"/> class.
    /// </summary>
    /// <param name="settlementId">The settlement.</param>
    /// <param name="passiveInvoiceId">The supplier invoice.</param>
    /// <param name="supplierPaymentId">The payment.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <param name="paidAt">The day of the payment.</param>
    /// <param name="withholdingType">The type of the withholding (such as "RT01").</param>
    /// <param name="amounts">The amounts of the line.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The identity of a line: the settlement, the invoice, the payment and the supplier, bound by name by the persistence mapping.")]
    public WithholdingSettlementLine(
        Guid settlementId,
        Guid passiveInvoiceId,
        Guid supplierPaymentId,
        Guid supplierId,
        string invoiceNumber,
        DateOnly paidAt,
        string withholdingType,
        WithholdingLineAmounts amounts)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        WithholdingSettlementId = settlementId;
        PassiveInvoiceId = passiveInvoiceId;
        SupplierPaymentId = supplierPaymentId;
        SupplierId = supplierId;
        InvoiceNumber = CatalogText.Required(invoiceNumber, InvoiceNumberMaxLength, nameof(invoiceNumber));
        PaidAt = paidAt;
        WithholdingType = CatalogText.Required(withholdingType, CodeMaxLength, nameof(withholdingType));
        Reason = CatalogText.Optional(amounts.Reason, CodeMaxLength, nameof(amounts));
        F24Code = CatalogText.Optional(amounts.F24Code, CodeMaxLength, nameof(amounts));
        GrossPaid = amounts.GrossPaid;
        TaxableAmount = amounts.TaxableAmount;
        RatePercent = amounts.RatePercent;
        WithheldAmount = amounts.WithheldAmount;
        DetailAssumed = amounts.DetailAssumed;
    }

    private WithholdingSettlementLine()
    {
        InvoiceNumber = string.Empty;
        WithholdingType = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the settlement the line belongs to.
    /// </summary>
    public Guid WithholdingSettlementId { get; }

    /// <summary>
    /// Gets the supplier invoice.
    /// </summary>
    public Guid PassiveInvoiceId { get; }

    /// <summary>
    /// Gets the payment the tax was withheld on.
    /// </summary>
    public Guid SupplierPaymentId { get; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; }

    /// <summary>
    /// Gets the number of the invoice.
    /// </summary>
    public string InvoiceNumber { get; }

    /// <summary>
    /// Gets the day of the payment.
    /// </summary>
    public DateOnly PaidAt { get; }

    /// <summary>
    /// Gets the type of the withholding (such as "RT01").
    /// </summary>
    public string WithholdingType { get; }

    /// <summary>
    /// Gets the reason code of the withholding.
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// Gets the F24 tax code the tax is paid with, if it is paid with the F24 form.
    /// </summary>
    public string? F24Code { get; }

    /// <summary>
    /// Gets the gross amount the payment stands for.
    /// </summary>
    public decimal GrossPaid { get; }

    /// <summary>
    /// Gets the taxable amount.
    /// </summary>
    public decimal TaxableAmount { get; }

    /// <summary>
    /// Gets the withholding rate in percent.
    /// </summary>
    public decimal? RatePercent { get; }

    /// <summary>
    /// Gets the tax withheld.
    /// </summary>
    public decimal WithheldAmount { get; }

    /// <summary>
    /// Gets a value indicating whether the taxable amount was assumed because the invoice does not state it.
    /// </summary>
    public bool DetailAssumed { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
