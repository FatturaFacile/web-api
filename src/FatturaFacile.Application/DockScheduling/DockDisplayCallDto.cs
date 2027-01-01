// <copyright file="DockDisplayCallDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A called truck of the yard display.</summary>
/// <param name="AppointmentId">The appointment id.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="TrailerPlate">The trailer plate.</param>
/// <param name="DockCode">The dock code.</param>
/// <param name="DockName">The dock name.</param>
/// <param name="CalledAt">The called at.</param>
/// <param name="Status">The status.</param>
public sealed record DockDisplayCallDto(
    Guid AppointmentId, string? TractorPlate, string? TrailerPlate, string? DockCode, string? DockName, DateTime? CalledAt, string Status);
