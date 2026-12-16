// <copyright file="SimulateFxRevaluationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Values the foreign currency positions at a period end and keeps the result as a draft; nothing is posted.</summary>
public sealed record SimulateFxRevaluationCommand : ICommand<CurrencyFxRevaluationDto>, ITransactionalRequest
{
    /// <summary>Gets the last day of the period.</summary>
    public DateOnly? PeriodEnd { get; init; }

    /// <summary>Gets the period type, "monthly", "quarterly" or "annual".</summary>
    public string? PeriodType { get; init; }

    /// <summary>Gets the currencies to revalue; empty for every one.</summary>
    public IReadOnlyList<string>? Currencies { get; init; }
}
