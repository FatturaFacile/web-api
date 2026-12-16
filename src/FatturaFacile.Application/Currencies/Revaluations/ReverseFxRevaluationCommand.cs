// <copyright file="ReverseFxRevaluationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Reverses a posted revaluation on the first day of the next period, or on a given later day.</summary>
/// <param name="Id">The revaluation.</param>
public sealed record ReverseFxRevaluationCommand(Guid Id) : ICommand<CurrencyFxRevaluationDto>, ITransactionalRequest
{
    /// <summary>Gets the day of the reversal, after the period end; the day the revaluation names by default.</summary>
    public DateOnly? ReversalDate { get; init; }
}
