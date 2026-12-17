// <copyright file="CockpitMrpDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The shortages of the latest run.</summary>
/// <param name="RunId">The run.</param>
/// <param name="Shortages">The number of shortages.</param>
/// <param name="Items">The first twenty by date.</param>
public sealed record CockpitMrpDto(Guid? RunId, int Shortages, IReadOnlyList<MrpShortageDto> Items);
