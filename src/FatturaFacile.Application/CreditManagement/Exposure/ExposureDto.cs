// <copyright file="ExposureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>The credit exposure of a customer against its credit limit.</summary>
public sealed record ExposureDto
{
    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the currency of the limit.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the credit limit in force; zero means no limit.</summary>
    public decimal CreditLimit { get; init; }

    /// <summary>Gets the open amount of the receivables.</summary>
    public decimal OpenInvoices { get; init; }

    /// <summary>Gets the open amount that is past due.</summary>
    public decimal OverdueAmount { get; init; }

    /// <summary>Gets the number of overdue receivables.</summary>
    public int OverdueInvoicesCount { get; init; }

    /// <summary>Gets the days past due of the oldest overdue receivable.</summary>
    public int MaxDaysOverdue { get; init; }

    /// <summary>Gets the delivery notes not yet invoiced.</summary>
    public decimal UnbilledDeliveryNotes { get; init; }

    /// <summary>Gets the confirmed orders not yet delivered.</summary>
    public decimal OpenOrders { get; init; }

    /// <summary>Gets the payments on account not yet allocated, which reduce the exposure.</summary>
    public decimal UnreconciledPayments { get; init; }

    /// <summary>Gets the total exposure.</summary>
    public decimal Exposure { get; init; }

    /// <summary>Gets the credit left under the limit, or <see langword="null"/> without a limit.</summary>
    public decimal? AvailableCredit { get; init; }

    /// <summary>Gets the share of the limit used, or <see langword="null"/> without a limit.</summary>
    public decimal? UtilisationPercent { get; init; }

    /// <summary>Gets a value indicating whether the exposure is above the limit.</summary>
    public bool IsOverLimit { get; init; }

    /// <summary>Gets the insured limit of the limit in force.</summary>
    public decimal InsuredLimit { get; init; }

    /// <summary>Gets the exposure above the insured limit.</summary>
    public decimal UninsuredExposure { get; init; }

    /// <summary>Gets the rating of the latest score.</summary>
    public string? Rating { get; init; }

    /// <summary>Gets the latest score.</summary>
    public decimal? Score { get; init; }
}
