// <copyright file="RunFxRevaluationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// Revalues the open items in a foreign currency at a date (Laravel "OpenItemFxRevaluationController@store").
/// </summary>
public sealed record RunFxRevaluationCommand : ICommand<IReadOnlyList<FxRevaluationDto>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the date of the revaluation.
    /// </summary>
    public DateOnly? RevaluationDate { get; init; }

    /// <summary>
    /// Gets the only currency to revalue; every foreign currency when empty.
    /// </summary>
    public string? Currency { get; init; }
}
