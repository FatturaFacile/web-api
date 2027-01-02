// <copyright file="ShiftCoverageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>How far a shift is covered.</summary>
/// <param name="ShiftId">The shift.</param>
/// <param name="Required">The volunteers needed.</param>
/// <param name="Covered">The places taken.</param>
/// <param name="Missing">The places empty.</param>
/// <param name="SubstitutionsRequested">The volunteers waiting for a substitute.</param>
/// <param name="AvailableVolunteerIds">The volunteers available and not on the shift.</param>
public sealed record ShiftCoverageDto(Guid ShiftId, int Required, int Covered, int Missing, int SubstitutionsRequested, IReadOnlyList<Guid> AvailableVolunteerIds);
