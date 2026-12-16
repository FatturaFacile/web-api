// <copyright file="CashPoolFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The filters of the list of cash pools; like in Laravel an empty one is ignored.</summary>
public sealed record CashPoolFilters
{
    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the pooling technique.</summary>
    public string? PoolingType { get; init; }
}
