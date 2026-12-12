// <copyright file="PickingLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.Lookups;

/// <summary>
/// The lists the picking forms choose from (Laravel "PickingLookupController").
/// </summary>
/// <param name="Carriers">The active shipping carriers, by name.</param>
/// <param name="Categories">The stock item categories, by name.</param>
public sealed record PickingLookupsDto(IReadOnlyList<WmsRefDto> Carriers, IReadOnlyList<WmsRefDto> Categories);
