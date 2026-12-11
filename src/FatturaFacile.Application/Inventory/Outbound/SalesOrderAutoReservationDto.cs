// <copyright file="SalesOrderAutoReservationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// The outcome of a stock reservation run of a sales order (the legacy "SalesOrderAutoReservationResource").
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="WarehouseId">The warehouse the stock was taken from.</param>
/// <param name="Status">The status: "pending", "reserved", "partial" or "failed".</param>
/// <param name="ReservedLines">The lines covered in full.</param>
/// <param name="ShortLines">The lines not covered in full.</param>
/// <param name="ShortQuantity">The quantity that could not be reserved, four decimals.</param>
/// <param name="Lines">The lines of the run.</param>
/// <param name="FailureReason">Why the run failed, if it did.</param>
/// <param name="Attempts">How many times the run was tried.</param>
/// <param name="ProcessedAt">When the run was processed, if it was.</param>
public sealed record SalesOrderAutoReservationDto(
    Guid Id,
    Guid SalesOrderId,
    Guid WarehouseId,
    string Status,
    int ReservedLines,
    int ShortLines,
    string ShortQuantity,
    IReadOnlyList<SalesOrderReservationLineDto> Lines,
    string? FailureReason,
    int Attempts,
    DateTime? ProcessedAt)
{
    /// <summary>
    /// Gets the JSON options that write and read the lines of a run.
    /// </summary>
    public static JsonSerializerOptions LineOptions { get; } = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Maps a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <returns>The DTO.</returns>
    public static SalesOrderAutoReservationDto From(SalesOrderAutoReservation run)
    {
        ArgumentNullException.ThrowIfNull(run);
        var lines = JsonSerializer.Deserialize<List<SalesOrderReservationLineDto>>(run.LinesJson, LineOptions) ?? [];
        return new SalesOrderAutoReservationDto(
            run.Id,
            run.SalesOrderId,
            run.WarehouseId,
            run.Status,
            run.ReservedLines,
            run.ShortLines,
            run.ShortQuantity.ToString("0.0000", CultureInfo.InvariantCulture),
            lines,
            run.FailureReason,
            run.Attempts,
            run.ProcessedAt);
    }
}
