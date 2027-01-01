// <copyright file="DockLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The lookups of the screens.</summary>
/// <param name="DockTypes">The dock types.</param>
/// <param name="Equipment">The equipment.</param>
/// <param name="Directions">The directions.</param>
/// <param name="Statuses">The statuses.</param>
/// <param name="ReferenceTypes">The reference types.</param>
/// <param name="Languages">The languages.</param>
/// <param name="Liabilities">The liabilities.</param>
/// <param name="Milestones">The milestones.</param>
/// <param name="Warehouses">The warehouses.</param>
/// <param name="GracePeriodMinutes">The grace period minutes.</param>
/// <param name="Thresholds">The thresholds.</param>
public sealed record DockLookupsDto(
    IReadOnlyList<string> DockTypes,
    IReadOnlyList<string> Equipment,
    IReadOnlyList<string> Directions,
    IReadOnlyList<string> Statuses,
    IReadOnlyList<string> ReferenceTypes,
    IReadOnlyList<string> Languages,
    IReadOnlyList<string> Liabilities,
    IReadOnlyList<string> Milestones,
    IReadOnlyList<DockWarehouseDto> Warehouses,
    int GracePeriodMinutes,
    DockThresholdsDto Thresholds);
