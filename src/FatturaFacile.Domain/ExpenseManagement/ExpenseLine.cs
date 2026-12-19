// <copyright file="ExpenseLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>A line of an expense report.</summary>
public sealed class ExpenseLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid ExpenseReportId { get; set; }

    /// <summary>Gets or sets the day of the expense.</summary>
    public DateOnly ExpenseDate { get; set; }

    /// <summary>Gets or sets the category.</summary>
    public Guid CategoryId { get; set; }

    /// <summary>Gets or sets the merchant.</summary>
    public string MerchantName { get; set; } = string.Empty;

    /// <summary>Gets or sets the tax number of the merchant.</summary>
    public string? MerchantTaxId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the amount in the currency of the receipt.</summary>
    public decimal OriginalAmount { get; set; }

    /// <summary>Gets or sets the currency of the receipt.</summary>
    public string OriginalCurrency { get; set; } = "EUR";

    /// <summary>Gets or sets the exchange rate to the currency of the report.</summary>
    public decimal ExchangeRate { get; set; } = 1m;

    /// <summary>Gets or sets the day of the exchange rate.</summary>
    public DateOnly? ExchangeRateDate { get; set; }

    /// <summary>Gets or sets the amount in the currency of the report.</summary>
    public decimal AmountInBaseCurrency { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the VAT amount in the currency of the report.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the VAT amount the company recovers.</summary>
    public decimal VatRecoverableAmount { get; set; }

    /// <summary>Gets or sets the payment method (see <see cref="ExpensePaymentMethods"/>).</summary>
    public string PaymentMethod { get; set; } = ExpensePaymentMethods.EmployeeOutOfPocket;

    /// <summary>Gets or sets the card statement line the expense is matched to.</summary>
    public Guid? CorporateCardTransactionId { get; set; }

    /// <summary>Gets or sets a value indicating whether the payment can be traced.</summary>
    public bool IsTraceablePayment { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the expense is a taxable benefit.</summary>
    public bool IsTaxableBenefit { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee is reimbursed.</summary>
    public bool IsReimbursable { get; set; } = true;

    /// <summary>Gets or sets the policy violations as JSON (a list of code, severity and parameters).</summary>
    public string? PolicyViolationsJson { get; set; }

    /// <summary>Gets or sets the project the expense is charged to.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets a value indicating whether the expense is billed to the customer.</summary>
    public bool BillableToCustomer { get; set; }

    /// <summary>Gets or sets the receipt.</summary>
    public Guid? ReceiptId { get; set; }

    /// <summary>Gets or sets the document of the receipt.</summary>
    public Guid? ReceiptDocumentId { get; set; }

    /// <summary>Gets or sets the SHA-256 of the receipt.</summary>
    public string? ReceiptSha256 { get; set; }

    /// <summary>Gets or sets the merchant name used to find duplicates.</summary>
    public string? NormalizedMerchant { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
