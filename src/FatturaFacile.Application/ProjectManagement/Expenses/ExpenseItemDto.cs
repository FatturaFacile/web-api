// <copyright file="ExpenseItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>One line of an expense report.</summary>
public sealed record ExpenseItemDto
{
    /// <summary>Gets the line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the report.</summary>
    public Guid ExpenseReportId { get; init; }

    /// <summary>Gets the day of the expense.</summary>
    public DateOnly ExpenseDate { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Guid? WbsNodeId { get; init; }

    /// <summary>Gets the category.</summary>
    public string CategoryCode { get; init; } = string.Empty;

    /// <summary>Gets what was bought.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the gross amount in the currency of the line.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the currency of the line.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the rate to the currency of the report.</summary>
    public decimal ExchangeRate { get; init; }

    /// <summary>Gets the VAT rate in percent.</summary>
    public decimal VatRate { get; init; }

    /// <summary>Gets the VAT included in the amount.</summary>
    public decimal VatAmount { get; init; }

    /// <summary>Gets a value indicating whether the customer pays the line.</summary>
    public bool IsBillable { get; init; }

    /// <summary>Gets a value indicating whether the employee is paid back.</summary>
    public bool IsReimbursable { get; init; }

    /// <summary>Gets the kilometres of a mileage line.</summary>
    public decimal? MileageKm { get; init; }

    /// <summary>Gets the rate per kilometre.</summary>
    public decimal? MileageRate { get; init; }

    /// <summary>Gets the file name of the receipt.</summary>
    public string? ReceiptName { get; init; }

    /// <summary>Gets where the receipt is downloaded.</summary>
    public string? ReceiptUrl { get; init; }

    /// <summary>Gets the billing status.</summary>
    public string BillingStatus { get; init; } = string.Empty;
}
