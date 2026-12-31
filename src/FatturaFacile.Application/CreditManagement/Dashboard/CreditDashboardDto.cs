// <copyright file="CreditDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.CreditManagement.Exposure;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>The credit dashboard.</summary>
public sealed record CreditDashboardDto
{
    /// <summary>Gets the day the figures are drawn on.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the open amount of the receivables.</summary>
    public decimal ReceivablesTotal { get; init; }

    /// <summary>Gets the part of the receivables that is past due.</summary>
    public decimal OverdueTotal { get; init; }

    /// <summary>Gets the share of the receivables that is past due.</summary>
    public decimal OverduePercentage { get; init; }

    /// <summary>Gets the gross value invoiced in the last ninety days.</summary>
    [JsonPropertyName("invoiced_last_90_days")]
    public decimal InvoicedLast90Days { get; init; }

    /// <summary>Gets the days sales outstanding (open receivables over the invoiced value of the last ninety days, times ninety), or <see langword="null"/> when nothing was invoiced.</summary>
    public decimal? DsoDays { get; init; }

    /// <summary>Gets the receivables by ageing bucket.</summary>
    public IReadOnlyList<CreditAgingBucketDto> OverdueByBucket { get; init; } = [];

    /// <summary>Gets the number of customers whose exposure is above their credit limit.</summary>
    public int CustomersOverLimit { get; init; }

    /// <summary>Gets the collection cases.</summary>
    public CreditDashboardCasesDto Cases { get; init; } = new();

    /// <summary>Gets the promises to pay.</summary>
    public CreditDashboardPromisesDto Promises { get; init; } = new();

    /// <summary>Gets the disputes.</summary>
    public CreditDashboardDisputesDto Disputes { get; init; } = new();

    /// <summary>Gets the number of credit limit requests waiting for a decision.</summary>
    public int PendingLimitRequests { get; init; }

    /// <summary>Gets the customers by rating of their latest score.</summary>
    public IReadOnlyList<RatingCountDto> RatingDistribution { get; init; } = [];

    /// <summary>Gets the credit insurance.</summary>
    public CreditDashboardInsuranceDto Insurance { get; init; } = new();

    /// <summary>Gets the five customers with the largest overdue amount.</summary>
    public IReadOnlyList<TopOverdueCustomerDto> TopOverdueCustomers { get; init; } = [];
}
