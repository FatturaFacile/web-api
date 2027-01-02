// <copyright file="ShiftAttentionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>A shift that misses volunteers or waits for a substitute.</summary>
/// <param name="Shift">The shift.</param>
/// <param name="Coverage">How far it is covered.</param>
/// <param name="Assignments">Who is on it, those waiting for a substitute first.</param>
public sealed record ShiftAttentionDto(ShiftDto Shift, ShiftCoverageDto Coverage, IReadOnlyList<ShiftAssignmentDto> Assignments);
