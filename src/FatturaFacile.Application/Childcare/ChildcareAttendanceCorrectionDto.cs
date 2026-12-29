// <copyright file="ChildcareAttendanceCorrectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>One corrected value of an attendance.</summary>
/// <param name="Id">The correction.</param>
/// <param name="AttendanceId">The attendance.</param>
/// <param name="Field">The field changed.</param>
/// <param name="OldValue">The previous value.</param>
/// <param name="NewValue">The new value.</param>
/// <param name="Reason">Why it changed.</param>
/// <param name="CorrectedBy">Who changed it.</param>
/// <param name="CreatedAt">When it changed.</param>
public sealed record ChildcareAttendanceCorrectionDto(Guid Id, Guid AttendanceId, string Field, string? OldValue, string? NewValue, string Reason, Guid? CorrectedBy, DateTime? CreatedAt);
