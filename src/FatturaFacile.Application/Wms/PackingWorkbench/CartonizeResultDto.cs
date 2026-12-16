// <copyright file="CartonizeResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The result of a cartonization: a preview of the proposed parcels, or the parcels opened with that content.
/// </summary>
/// <param name="Applied">Whether the parcels were created.</param>
/// <param name="Plan">The proposal.</param>
/// <param name="Parcels">The parcels created; empty for a preview.</param>
public sealed record CartonizeResultDto(bool Applied, CartonPlanDto Plan, IReadOnlyList<ShipmentParcelDto> Parcels);
