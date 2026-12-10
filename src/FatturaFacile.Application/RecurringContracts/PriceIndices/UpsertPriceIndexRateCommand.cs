// <copyright file="UpsertPriceIndexRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.PriceIndices;

/// <summary>
/// Stores the value of a price index for a month: a new rate, or the new value of the rate that exists for the index and the
/// month.
/// </summary>
public sealed record UpsertPriceIndexRateCommand : ICommand<PriceIndexRateDto>, ITransactionalRequest
{
    /// <summary>Gets the index, the published index types.</summary>
    public Optional<string?> IndexType { get; init; }

    /// <summary>Gets the month ("yyyy-MM").</summary>
    public Optional<string?> Period { get; init; }

    /// <summary>Gets the index value (above zero).</summary>
    public Optional<decimal?> IndexValue { get; init; }

    /// <summary>Gets the publication day.</summary>
    public Optional<DateOnly?> PublishedAt { get; init; }

    /// <summary>Gets the source of the value.</summary>
    public Optional<string?> SourceReference { get; init; }
}
