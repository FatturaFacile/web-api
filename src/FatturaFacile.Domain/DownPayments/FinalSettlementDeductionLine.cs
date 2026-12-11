// <copyright file="FinalSettlementDeductionLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// A negative deduction line of a final settlement invoice (table "final_settlement_deduction_lines", Laravel
/// "FinalSettlementDeductionLine"): what it takes back of one advance invoice at one VAT rate.
/// </summary>
public sealed class FinalSettlementDeductionLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FinalSettlementDeductionLine"/> class.
    /// </summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="finalInvoiceId">The final invoice.</param>
    /// <param name="vatPercentage">The VAT rate.</param>
    /// <param name="net">The net deducted.</param>
    /// <param name="vat">The VAT deducted.</param>
    /// <param name="gross">The gross deducted.</param>
    public FinalSettlementDeductionLine(Guid chainId, Guid finalInvoiceId, decimal vatPercentage, decimal net, decimal vat, decimal gross)
    {
        ChainId = chainId;
        FinalInvoiceId = finalInvoiceId;
        VatPercentage = vatPercentage;
        DeductedNet = net;
        DeductedVat = vat;
        DeductedGross = gross;
    }

    /// <summary>Initializes a new instance of the <see cref="FinalSettlementDeductionLine"/> class for the persistence layer.</summary>
    private FinalSettlementDeductionLine()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the chain.</summary>
    public Guid ChainId { get; }

    /// <summary>Gets the final invoice.</summary>
    public Guid FinalInvoiceId { get; }

    /// <summary>Gets the line of the final invoice.</summary>
    public Guid? FinalInvoiceItemId { get; private set; }

    /// <summary>Gets the link of the advance invoice.</summary>
    public Guid? ReferencedLinkId { get; private set; }

    /// <summary>Gets the number of the advance invoice.</summary>
    public string? ReferencedInvoiceNumber { get; private set; }

    /// <summary>Gets the date of the advance invoice.</summary>
    public DateOnly? ReferencedInvoiceDate { get; private set; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal VatPercentage { get; }

    /// <summary>Gets the net deducted.</summary>
    public decimal DeductedNet { get; }

    /// <summary>Gets the VAT deducted.</summary>
    public decimal DeductedVat { get; }

    /// <summary>Gets the gross deducted.</summary>
    public decimal DeductedGross { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Sets the advance invoice the line deducts.</summary>
    /// <param name="linkId">The link of the advance.</param>
    /// <param name="number">The number of the advance invoice.</param>
    /// <param name="date">The date of the advance invoice.</param>
    /// <param name="finalItemId">The line of the final invoice.</param>
    public void Reference(Guid linkId, string number, DateOnly date, Guid? finalItemId)
    {
        ReferencedLinkId = linkId;
        ReferencedInvoiceNumber = number;
        ReferencedInvoiceDate = date;
        FinalInvoiceItemId = finalItemId;
    }
}
