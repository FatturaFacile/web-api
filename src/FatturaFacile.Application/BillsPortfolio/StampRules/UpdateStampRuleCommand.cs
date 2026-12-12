// <copyright file="UpdateStampRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>Changes a stamp duty rule of the company.</summary>
public sealed record UpdateStampRuleCommand : ICommand<StampRuleDto>, ITransactionalRequest, IStampRuleBody
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Country { get; init; }

    /// <inheritdoc/>
    public Optional<string?> EffectType { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> RatePerMille { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> RoundingUnit { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MinAmount { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<string?> LegalReference { get; init; }
}
