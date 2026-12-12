// <copyright file="CreateRecurringCashItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Creates a recurring cash item: it is active.
/// </summary>
public sealed record CreateRecurringCashItemCommand : ICommand<RecurringCashItemDto>, ITransactionalRequest
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the category, "other" when left out.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the direction: inflow or outflow.</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the amount of every occurrence.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the frequency: weekly, monthly, quarterly or yearly.</summary>
    public Optional<string?> Frequency { get; init; }

    /// <summary>Gets the date of the next occurrence.</summary>
    public Optional<DateOnly?> NextDate { get; init; }

    /// <summary>Gets the date after which the item stops, if any.</summary>
    public Optional<DateOnly?> EndDate { get; init; }
}
