// <copyright file="DailyProjectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>One day of a liquidity projection.</summary>
public sealed record DailyProjectionDto
{
    /// <summary>Gets the day (yyyy-MM-dd).</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the receipts of the day.</summary>
    public BandDto Inflows { get; init; } = new(0m, 0m, 0m);

    /// <summary>Gets the payments of the day, without the statutory ones.</summary>
    public BandDto Outflows { get; init; } = new(0m, 0m, 0m);

    /// <summary>Gets the statutory events of the day.</summary>
    public IReadOnlyList<StatutoryEventDto> StatutoryOutflows { get; init; } = [];

    /// <summary>Gets the sum of the statutory events.</summary>
    public decimal StatutoryTotal { get; init; }

    /// <summary>Gets the interest charged on a negative balance.</summary>
    public BandDto FinancingCost { get; init; } = new(0m, 0m, 0m);

    /// <summary>Gets the closing balance.</summary>
    public BandDto Balance { get; init; } = new(0m, 0m, 0m);
}
