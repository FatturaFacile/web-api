// <copyright file="ListMeterReadingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Meters;

/// <summary>Lists the meter readings of an asset, latest first (Laravel "AssetOperationsController::meterReadings").</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="MeterCode">The meter to list, or <see langword="null"/> for all.</param>
/// <param name="Grid">The paging and column filters.</param>
public sealed record ListMeterReadingsQuery(Guid AssetId, string? MeterCode, GridRequest Grid) : IQuery<GridResult<AssetMeterReadingDto>>;
