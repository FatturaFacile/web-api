// <copyright file="IStampRuleBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>The fields of a stamp duty rule.</summary>
public interface IStampRuleBody
{
    /// <summary>Gets the country.</summary>
    public Optional<string?> Country { get; }

    /// <summary>Gets the kind of bill.</summary>
    public Optional<string?> EffectType { get; }

    /// <summary>Gets the rate per mille.</summary>
    public Optional<decimal?> RatePerMille { get; }

    /// <summary>Gets the block the duty is charged on.</summary>
    public Optional<decimal?> RoundingUnit { get; }

    /// <summary>Gets the smallest duty.</summary>
    public Optional<decimal?> MinAmount { get; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; }

    /// <summary>Gets whether the rule is used.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the legal reference.</summary>
    public Optional<string?> LegalReference { get; }
}
