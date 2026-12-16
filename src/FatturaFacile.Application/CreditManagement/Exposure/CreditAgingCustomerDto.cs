// <copyright file="CreditAgingCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>The ageing of the open receivables of a customer.</summary>
public sealed record CreditAgingCustomerDto
{
    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the open amount of each bucket, by bucket key.</summary>
    public IReadOnlyDictionary<string, decimal> Buckets { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the open amount of the customer.</summary>
    public decimal Total { get; init; }
}
