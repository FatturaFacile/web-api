// <copyright file="CalculateInterestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Calculation;

/// <summary>Calculates the interest and fee of an open item, or of an amount and a due date typed in.</summary>
public sealed record CalculateInterestQuery : IQuery<InterestCalculationDto>
{
    /// <summary>Gets the open item.</summary>
    public Optional<Guid?> ReceivableItemId { get; init; }

    /// <summary>Gets the amount, when no open item is given.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the due date, when no open item is given.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the currency, when no open item is given.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the jurisdiction, when no open item is given.</summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>Gets the calculation date, today by default.</summary>
    public Optional<DateOnly?> AsOf { get; init; }

    /// <summary>Gets the dunning level whose fee is added.</summary>
    public Optional<int?> Level { get; init; }
}
