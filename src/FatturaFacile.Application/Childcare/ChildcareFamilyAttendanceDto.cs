// <copyright file="ChildcareFamilyAttendanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A day of attendance as the family sees it.</summary>
/// <param name="Date">The day.</param>
/// <param name="Status">present or absent.</param>
/// <param name="AbsenceReason">Why the child was away.</param>
/// <param name="CheckInAt">Arrival, HH:mm (UTC).</param>
/// <param name="CheckOutAt">Departure, HH:mm (UTC).</param>
public sealed record ChildcareFamilyAttendanceDto(DateOnly Date, string Status, string? AbsenceReason, string? CheckInAt, string? CheckOutAt);
