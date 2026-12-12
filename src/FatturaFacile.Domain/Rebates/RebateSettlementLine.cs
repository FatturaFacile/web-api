// <copyright file="RebateSettlementLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// A row of the analytical breakdown of a settlement proposal: an invoice or credit note with its share of the rebate, a contribution or the
/// fixed bonus, table "rebate_settlement_lines" (Laravel "RebateSettlementLine").
/// </summary>
public sealed class RebateSettlementLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest reference.</summary>
    public const int ReferenceMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="RebateSettlementLine"/> class.
    /// </summary>
    /// <param name="settlementId">The settlement proposal.</param>
    /// <param name="lineType">The kind of row, see <see cref="RebateSettlementLineTypes"/>.</param>
    /// <param name="passiveInvoiceId">The supplier invoice, if the row is one.</param>
    /// <param name="reference">The invoice number, the description of the contribution or the code of the agreement.</param>
    /// <param name="referenceDate">The date of the invoice, the due date of the contribution or the end of the period.</param>
    /// <param name="netAmount">The net amount the rebate was computed on.</param>
    /// <param name="rebateAmount">The share of the rebate.</param>
    /// <exception cref="ArgumentOutOfRangeException">The kind is unknown.</exception>
    public RebateSettlementLine(Guid settlementId, string lineType, Guid? passiveInvoiceId, string? reference, DateOnly? referenceDate, decimal netAmount, decimal rebateAmount)
    {
        SettlementId = settlementId;
        LineType = RebateSettlementLineTypes.All.Contains(lineType, StringComparer.Ordinal) ? lineType : throw new ArgumentOutOfRangeException(nameof(lineType), lineType, "Unknown settlement line type.");
        PassiveInvoiceId = passiveInvoiceId;
        Reference = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));
        ReferenceDate = referenceDate;
        NetAmount = Math.Round(netAmount, 2, MidpointRounding.AwayFromZero);
        RebateAmount = Math.Round(rebateAmount, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Initializes a new instance of the <see cref="RebateSettlementLine"/> class for the persistence layer.</summary>
    private RebateSettlementLine()
    {
        LineType = RebateSettlementLineTypes.Invoice;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the settlement proposal.</summary>
    public Guid SettlementId { get; }

    /// <summary>Gets the kind of row.</summary>
    public string LineType { get; }

    /// <summary>Gets the supplier invoice.</summary>
    public Guid? PassiveInvoiceId { get; }

    /// <summary>Gets the reference.</summary>
    public string? Reference { get; }

    /// <summary>Gets the date of the reference.</summary>
    public DateOnly? ReferenceDate { get; }

    /// <summary>Gets the net amount the rebate was computed on.</summary>
    public decimal NetAmount { get; }

    /// <summary>Gets the share of the rebate.</summary>
    public decimal RebateAmount { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
