// <copyright file="PosSessionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A cashier shift as returned by the API. The drawer totals stay hidden until the shift is closed (blind count).</summary>
public sealed record PosSessionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the till.</summary>
    public Guid PosTerminalId { get; init; }

    /// <summary>Gets the cashier.</summary>
    public Guid CashierUserId { get; init; }

    /// <summary>Gets when it started.</summary>
    public DateTime OpenedAt { get; init; }

    /// <summary>Gets when it was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the opening float.</summary>
    public decimal OpeningCashFloat { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the paid orders.</summary>
    public int OrdersCount { get; init; }

    /// <summary>Gets the gross sales.</summary>
    public decimal TotalSales { get; init; }

    /// <summary>Gets the ledger entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the expected cash, once closed.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? ExpectedClosingCash { get; init; }

    /// <summary>Gets the counted cash, once closed.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? CountedClosingCash { get; init; }

    /// <summary>Gets the difference, once closed.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? CashDifferenceAmount { get; init; }
}
