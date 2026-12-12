// <copyright file="RebateAccrualLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The attribution of a supplier invoice to an accrual run, table "rebate_accrual_lines" (Laravel "RebateAccrualLine"). The net amount
/// is signed: credit notes are negative.
/// </summary>
public sealed class RebateAccrualLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RebateAccrualLine"/> class.
    /// </summary>
    /// <param name="accrualRunId">The run.</param>
    /// <param name="passiveInvoiceId">The supplier invoice.</param>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <param name="documentType">The document type of the invoice.</param>
    /// <param name="invoiceDate">The date of the invoice.</param>
    /// <param name="netAmount">The signed net amount.</param>
    public RebateAccrualLine(Guid accrualRunId, Guid? passiveInvoiceId, string? invoiceNumber, string? documentType, DateOnly? invoiceDate, decimal netAmount)
    {
        AccrualRunId = accrualRunId;
        PassiveInvoiceId = passiveInvoiceId;
        InvoiceNumber = invoiceNumber;
        DocumentType = documentType;
        InvoiceDate = invoiceDate;
        NetAmount = netAmount;
    }

    /// <summary>Initializes a new instance of the <see cref="RebateAccrualLine"/> class for the persistence layer.</summary>
    private RebateAccrualLine()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the run.</summary>
    public Guid AccrualRunId { get; }

    /// <summary>Gets the supplier invoice.</summary>
    public Guid? PassiveInvoiceId { get; }

    /// <summary>Gets the number of the invoice.</summary>
    public string? InvoiceNumber { get; }

    /// <summary>Gets the document type of the invoice.</summary>
    public string? DocumentType { get; }

    /// <summary>Gets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; }

    /// <summary>Gets the signed net amount.</summary>
    public decimal NetAmount { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
