// <copyright file="PalletPlanResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// The pallets of one destination.
/// </summary>
/// <param name="Pallets">The pallets.</param>
/// <param name="Unplaced">The parcels left out.</param>
public sealed record PalletPlanResult(IReadOnlyList<PlannedPalletDto> Pallets, IReadOnlyList<UnplacedParcelDto> Unplaced);
