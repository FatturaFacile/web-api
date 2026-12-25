// <copyright file="CalculatedLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A lot with its amounts as calculated now.</summary>
public sealed record CalculatedLotDto : LotDto
{
    /// <summary>Gets the unrealized profit less the reversed depreciation.</summary>
    public string NetUnrealized { get; init; } = string.Empty;

    /// <summary>Gets the share of the two parties in the aggregate, six decimals.</summary>
    public string Factor { get; init; } = string.Empty;
}
