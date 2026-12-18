// <copyright file="OvertimeRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The writable values of an overtime rule.</summary>
public abstract record OvertimeRuleFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the basis, daily or weekly.</summary>
    public Optional<string?> Basis { get; init; }

    /// <summary>Gets the minutes after which the tier starts.</summary>
    public Optional<int?> ThresholdMinutes { get; init; }

    /// <summary>Gets the premium in percent.</summary>
    public Optional<decimal?> PremiumPercent { get; init; }

    /// <summary>Gets the wage type.</summary>
    public Optional<string?> WageTypeCode { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets the active flag.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the law or agreement the rule comes from.</summary>
    public Optional<string?> SourceReference { get; init; }

    /// <summary>Gets the time bank flag.</summary>
    public Optional<bool?> TimeBankEligible { get; init; }

    /// <summary>Gets the share credited to the time bank, in percent.</summary>
    public Optional<decimal?> TimeBankCreditPercent { get; init; }
}
