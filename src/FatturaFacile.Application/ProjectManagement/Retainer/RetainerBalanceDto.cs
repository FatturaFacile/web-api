// <copyright file="RetainerBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>The balance of the prepaid retainer of a contract.</summary>
public sealed record RetainerBalanceDto
{
    /// <summary>Gets the unit the bank is counted in: hours or amount.</summary>
    public string Unit { get; init; } = string.Empty;

    /// <summary>Gets the hours of the allowance.</summary>
    public decimal AllowanceHours { get; init; }

    /// <summary>Gets the amount of the allowance.</summary>
    public decimal AllowanceAmount { get; init; }

    /// <summary>Gets the hours topped up.</summary>
    public decimal ToppedUpHours { get; init; }

    /// <summary>Gets the amount topped up.</summary>
    public decimal ToppedUpAmount { get; init; }

    /// <summary>Gets the hours burned.</summary>
    public decimal ConsumedHours { get; init; }

    /// <summary>Gets the amount burned.</summary>
    public decimal ConsumedAmount { get; init; }

    /// <summary>Gets the hours left.</summary>
    public decimal RemainingHours { get; init; }

    /// <summary>Gets the amount left.</summary>
    public decimal RemainingAmount { get; init; }

    /// <summary>Gets what is left, as a percentage of the bank.</summary>
    public decimal RemainingPercent { get; init; }

    /// <summary>Gets the threshold of the low balance alert.</summary>
    public decimal LowBalanceThresholdPercent { get; init; }

    /// <summary>Gets a value indicating whether the balance fell to the threshold.</summary>
    public bool IsLowBalance { get; init; }
}
