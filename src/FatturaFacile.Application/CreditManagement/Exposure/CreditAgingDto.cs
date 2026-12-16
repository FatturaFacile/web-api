// <copyright file="CreditAgingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>The ageing of the open receivables, in total and by customer.</summary>
public sealed record CreditAgingDto
{
    /// <summary>Gets the day the ageing is drawn on.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the buckets, in the order of their key.</summary>
    public IReadOnlyList<CreditAgingBucketDto> Buckets { get; init; } = [];

    /// <summary>Gets the open amount of every receivable.</summary>
    public decimal Total { get; init; }

    /// <summary>Gets the customers with open receivables, the largest first.</summary>
    public IReadOnlyList<CreditAgingCustomerDto> Customers { get; init; } = [];
}
