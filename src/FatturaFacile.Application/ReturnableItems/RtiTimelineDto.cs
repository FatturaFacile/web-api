// <copyright file="RtiTimelineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The history of a unit.</summary>
/// <param name="Unit">The unit.</param>
/// <param name="Events">The events.</param>
/// <param name="Demurrage">The demurrage.</param>
public sealed record RtiTimelineDto(RtiUnitDto Unit, IReadOnlyList<RtiTimelineEventDto> Events, RtiUnitDemurrageDto? Demurrage);
