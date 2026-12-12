// <copyright file="SlottingBinDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// A bin of a slotting recommendation (Laravel "fromBin:id,code").
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="Code">The bin code.</param>
public sealed record SlottingBinDto(Guid Id, string Code);
