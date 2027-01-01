// <copyright file="RtiTimelineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The history of a unit.</summary>
public sealed record RtiTimelineDto(RtiUnitDto Unit, IReadOnlyList<RtiTimelineEventDto> Events, RtiUnitDemurrageDto? Demurrage);
