// <copyright file="ShiftAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>A volunteer on a shift.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="ShiftId">The shift.</param>
/// <param name="VolunteerId">The volunteer.</param>
/// <param name="Status">The status.</param>
/// <param name="ReplacedById">The assignment that took its place.</param>
public sealed record ShiftAssignmentDto(Guid Id, Guid ShiftId, Guid VolunteerId, string Status, Guid? ReplacedById);
