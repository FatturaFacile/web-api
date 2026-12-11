// <copyright file="LocationLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// A storage bin of a warehouse.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The bin code.</param>
/// <param name="Path">The path "zone-aisle-rack-bin".</param>
/// <param name="ZoneType">The type of the zone.</param>
/// <param name="IsQuarantine">Whether the bin is in a quarantine zone.</param>
public sealed record LocationLookupDto(Guid Id, string Code, string Path, string? ZoneType, bool IsQuarantine);
