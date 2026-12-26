// <copyright file="ProjectionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>Everything a liquidity projection is computed from.</summary>
public sealed record ProjectionInput
{
    /// <summary>Gets the day the projection starts from; the first bucket is the day after.</summary>
    public DateOnly Today { get; init; }

    /// <summary>Gets the days projected.</summary>
    public int HorizonDays { get; init; }

    /// <summary>Gets the cash today.</summary>
    public decimal StartingCash { get; init; }

    /// <summary>Gets the open receivables.</summary>
    public IReadOnlyList<ProjectionReceivable> Receivables { get; init; } = [];

    /// <summary>Gets the open supplier bills.</summary>
    public IReadOnlyList<ProjectionPayment> Payables { get; init; } = [];

    /// <summary>Gets the occurrences of the recurring items.</summary>
    public IReadOnlyList<ProjectionPayment> Recurring { get; init; } = [];

    /// <summary>Gets the statutory events.</summary>
    public IReadOnlyList<StatutoryEventDto> Statutory { get; init; } = [];

    /// <summary>Gets the what-if overrides.</summary>
    public WhatIfDto WhatIf { get; init; } = new();
}
