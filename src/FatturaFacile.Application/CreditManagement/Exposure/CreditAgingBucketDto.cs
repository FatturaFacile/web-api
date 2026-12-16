// <copyright file="CreditAgingBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>One ageing bucket of the open receivables.</summary>
public sealed record CreditAgingBucketDto
{
    /// <summary>Gets the key of the bucket: current, d1_30, d31_60, d61_90 or d90_plus.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the open amount in the bucket.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the number of receivables in the bucket.</summary>
    public int InvoicesCount { get; init; }
}
