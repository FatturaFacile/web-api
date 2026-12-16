// <copyright file="StoreSafeHarbourRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.SafeHarbour;

/// <summary>Stores, or replaces, the safe harbour rate of the company for a year, currency, direction and category.</summary>
public sealed record StoreSafeHarbourRateCommand : ICommand<SafeHarbourRateDto>, ITransactionalRequest
{
    /// <summary>Gets the fiscal year, 2000 to 2100.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the direction, one of the safe harbour directions.</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the category; operational when absent.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the minimum rate of an advance to a related party, in percent; required for that direction.</summary>
    public Optional<decimal?> MinLendingRate { get; init; }

    /// <summary>Gets the maximum rate of a loan from a related party, in percent; required for that direction.</summary>
    public Optional<decimal?> MaxBorrowingRate { get; init; }

    /// <summary>Gets the circular the rate comes from.</summary>
    public Optional<string?> CircularReference { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
