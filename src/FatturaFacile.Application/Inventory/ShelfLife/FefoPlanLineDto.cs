// <copyright file="FefoPlanLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// One stop of a first-expired-first-out plan: a quantity to take from one stock record.
/// </summary>
/// <param name="QuantId">The stock record.</param>
/// <param name="WarehouseBinId">The bin.</param>
/// <param name="BinCode">The code of the bin.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="LotNumber">The number of the lot, if any.</param>
/// <param name="Quantity">The quantity to take (four decimals).</param>
/// <param name="ExpirationDate">The expiration date of the lot, if any.</param>
/// <param name="BestBeforeDate">The best-before date of the lot, if any.</param>
/// <param name="GoverningDate">The date that governs the lot, if any.</param>
/// <param name="RemainingDays">The days of shelf life left on the reference day, if known.</param>
/// <param name="TotalDays">The days of the whole shelf life, if known.</param>
/// <param name="ResidualPercent">The share of the shelf life left, if known.</param>
/// <param name="TrafficLight">The traffic-light class, if known.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record FefoPlanLineDto(
    Guid QuantId,
    Guid WarehouseBinId,
    string BinCode,
    Guid? LotId,
    string? LotNumber,
    string Quantity,
    DateOnly? ExpirationDate,
    DateOnly? BestBeforeDate,
    DateOnly? GoverningDate,
    int? RemainingDays,
    int? TotalDays,
    decimal? ResidualPercent,
    string? TrafficLight);
