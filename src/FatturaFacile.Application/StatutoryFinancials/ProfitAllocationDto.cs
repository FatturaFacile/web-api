// <copyright file="ProfitAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The proposed allocation of the result.</summary>
public sealed record ProfitAllocationDto
{
    /// <summary>Gets the article of law.</summary>
    public string Article { get; init; } = string.Empty;

    /// <summary>Gets the net result.</summary>
    public string NetProfit { get; init; } = "0.0000";

    /// <summary>Gets the result carried forward from before.</summary>
    public string CarriedForwardIn { get; init; } = "0.0000";

    /// <summary>Gets the balance sheet profit.</summary>
    public string BalanceSheetProfit { get; init; } = "0.0000";

    /// <summary>Gets the share capital.</summary>
    public string ShareCapital { get; init; } = "0.0000";

    /// <summary>Gets the cap of the legal reserve.</summary>
    public string LegalReserveCap { get; init; } = "0.0000";

    /// <summary>Gets the legal reserve already there.</summary>
    public string LegalReserveExisting { get; init; } = "0.0000";

    /// <summary>Gets the room left to the cap.</summary>
    public string LegalReserveRoom { get; init; } = "0.0000";

    /// <summary>Gets the allocation to the legal reserve.</summary>
    public string LegalReserveAllocation { get; init; } = "0.0000";

    /// <summary>Gets a value indicating whether the cap is reached.</summary>
    public bool LegalReserveCapReached { get; init; }

    /// <summary>Gets the dividends.</summary>
    public string Dividends { get; init; } = "0.0000";

    /// <summary>Gets the other reserves.</summary>
    public string OtherReserves { get; init; } = "0.0000";

    /// <summary>Gets the result carried forward.</summary>
    public string CarriedForwardOut { get; init; } = "0.0000";

    /// <summary>Gets the warnings.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];
}
