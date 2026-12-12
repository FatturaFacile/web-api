// <copyright file="RevalueBankFxCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>Revalues the foreign currency bank accounts at a period end and posts the unrealised differences.</summary>
public sealed record RevalueBankFxCommand : ICommand<IReadOnlyList<BankFxRevaluationDto>>, ITransactionalRequest
{
    /// <summary>Gets the period end.</summary>
    public Optional<DateOnly?> PeriodEndDate { get; init; }

    /// <summary>Gets the only currency to revalue.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the spot rate of earlier versions, which is no longer accepted.</summary>
    public Optional<decimal?> SpotRate { get; init; }
}
