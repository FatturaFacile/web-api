// <copyright file="PrjExpenseItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>One line of an expense report. Amounts are gross, in the currency of the line.</summary>
public sealed class PrjExpenseItem : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid ExpenseReportId { get; set; }

    /// <summary>Gets or sets the day of the expense.</summary>
    public DateOnly ExpenseDate { get; set; }

    /// <summary>Gets or sets the project that carries the cost.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the WBS node of the project.</summary>
    public Guid? WbsNodeId { get; set; }

    /// <summary>Gets or sets the category.</summary>
    public string CategoryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets what was bought.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the gross amount in the currency of the line.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the currency of the line.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the rate from the currency of the line to the currency of the report.</summary>
    public decimal ExchangeRate { get; set; } = 1m;

    /// <summary>Gets or sets the VAT rate in percent.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the VAT included in the amount.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets a value indicating whether the customer pays the line.</summary>
    public bool IsBillable { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee is paid back.</summary>
    public bool IsReimbursable { get; set; } = true;

    /// <summary>Gets or sets the kilometres of a mileage line.</summary>
    public decimal? MileageKm { get; set; }

    /// <summary>Gets or sets the rate per kilometre of a mileage line.</summary>
    public decimal? MileageRate { get; set; }

    /// <summary>Gets or sets the storage path of the receipt.</summary>
    public string? ReceiptPath { get; set; }

    /// <summary>Gets or sets the file name of the receipt as uploaded.</summary>
    public string? ReceiptOriginalName { get; set; }

    /// <summary>Gets or sets the billing status: Unbilled, ReadyToBill.</summary>
    public string BillingStatus { get; set; } = PrjTimesheetVocabulary.Unbilled;

    /// <summary>Gets or sets the cost entry the approval booked.</summary>
    public Guid? ProjectCostEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
