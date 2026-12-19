// <copyright file="ExpenseClaimLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A line of an expense report.</summary>
public sealed record ExpenseClaimLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the report.</summary>
    public Guid ExpenseReportId { get; init; }

    /// <summary>Gets the day of the expense.</summary>
    public DateOnly ExpenseDate { get; init; }

    /// <summary>Gets the category identifier.</summary>
    public Guid CategoryId { get; init; }

    /// <summary>Gets the category.</summary>
    public ExpenseClaimCategoryDto? Category { get; init; }

    /// <summary>Gets the merchant.</summary>
    public string MerchantName { get; init; } = string.Empty;

    /// <summary>Gets the tax identifier of the merchant.</summary>
    public string? MerchantTaxId { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the amount in the currency of the payment.</summary>
    public decimal OriginalAmount { get; init; }

    /// <summary>Gets the currency of the payment.</summary>
    public string OriginalCurrency { get; init; } = string.Empty;

    /// <summary>Gets the exchange rate to the base currency.</summary>
    public decimal ExchangeRate { get; init; }

    /// <summary>Gets the day of the exchange rate.</summary>
    public DateOnly? ExchangeRateDate { get; init; }

    /// <summary>Gets the amount in the base currency.</summary>
    public decimal AmountInBaseCurrency { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal VatRate { get; init; }

    /// <summary>Gets the VAT amount.</summary>
    public decimal VatAmount { get; init; }

    /// <summary>Gets the recoverable VAT amount.</summary>
    public decimal VatRecoverableAmount { get; init; }

    /// <summary>Gets the payment method.</summary>
    public string PaymentMethod { get; init; } = string.Empty;

    /// <summary>Gets the matched corporate card statement line.</summary>
    public Guid? CorporateCardTransactionId { get; init; }

    /// <summary>Gets a value indicating whether the payment is traceable.</summary>
    public bool IsTraceablePayment { get; init; }

    /// <summary>Gets a value indicating whether the line is a taxable benefit.</summary>
    public bool IsTaxableBenefit { get; init; }

    /// <summary>Gets a value indicating whether the line is reimbursed.</summary>
    public bool IsReimbursable { get; init; }

    /// <summary>Gets the policy violations.</summary>
    public IReadOnlyList<ExpenseViolation> PolicyViolations { get; init; } = [];

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets a value indicating whether the expense is billed to a customer.</summary>
    public bool BillableToCustomer { get; init; }

    /// <summary>Gets the receipt.</summary>
    public Guid? ReceiptId { get; init; }

    /// <summary>Gets the document of the receipt.</summary>
    public Guid? ReceiptDocumentId { get; init; }

    /// <summary>Gets the SHA-256 of the receipt.</summary>
    public string? ReceiptSha256 { get; init; }

    /// <summary>Gets a value indicating whether a receipt is attached.</summary>
    public bool HasReceipt { get; init; }

    /// <summary>Gets the journey when the line is a mileage claim.</summary>
    public ExpenseClaimMileageDto? Mileage { get; init; }
}
