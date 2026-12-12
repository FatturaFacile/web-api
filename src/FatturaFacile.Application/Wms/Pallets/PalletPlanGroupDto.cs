// <copyright file="PalletPlanGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// The plan of one destination and carrier.
/// </summary>
/// <param name="DestinationKey">The grouping key.</param>
/// <param name="DestinationCountry">The country.</param>
/// <param name="DestinationPostalCode">The postal code.</param>
/// <param name="Carrier">The carrier.</param>
/// <param name="Orders">The orders.</param>
/// <param name="ParcelsCount">The number of parcels.</param>
/// <param name="Pallets">The pallets.</param>
/// <param name="Unplaced">The parcels left out.</param>
public sealed record PalletPlanGroupDto(
    string DestinationKey,
    string? DestinationCountry,
    string? DestinationPostalCode,
    string? Carrier,
    IReadOnlyList<PalletOrderRefDto> Orders,
    int ParcelsCount,
    IReadOnlyList<PlannedPalletDto> Pallets,
    IReadOnlyList<UnplacedParcelDto> Unplaced);
