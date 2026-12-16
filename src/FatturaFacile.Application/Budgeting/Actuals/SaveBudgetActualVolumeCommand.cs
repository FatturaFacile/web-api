// <copyright file="SaveBudgetActualVolumeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>Records the quantity of a combination and month; recording it again replaces it.</summary>
public sealed record SaveBudgetActualVolumeCommand : BudgetLineKeyFields, ICommand<BudgetActualVolumeDto>, ITransactionalRequest
{
    /// <summary>Gets the month.</summary>
    public Optional<string?> Month { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }
}
