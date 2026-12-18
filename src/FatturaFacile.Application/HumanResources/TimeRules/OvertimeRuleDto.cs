// <copyright file="OvertimeRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>An overtime rule as the API shows it.</summary>
public sealed record OvertimeRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the basis.</summary>
    public string Basis { get; init; } = string.Empty;

    /// <summary>Gets the minutes after which the tier starts.</summary>
    public int ThresholdMinutes { get; init; }

    /// <summary>Gets the premium in percent.</summary>
    public decimal PremiumPercent { get; init; }

    /// <summary>Gets the wage type.</summary>
    public string? WageTypeCode { get; init; }

    /// <summary>Gets the priority.</summary>
    public int Priority { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets a value indicating whether the rule is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the law or agreement the rule comes from.</summary>
    public string? SourceReference { get; init; }

    /// <summary>Gets a value indicating whether the overtime can be credited to the time bank.</summary>
    public bool TimeBankEligible { get; init; }

    /// <summary>Gets the share credited to the time bank, in percent.</summary>
    public decimal TimeBankCreditPercent { get; init; }
}
