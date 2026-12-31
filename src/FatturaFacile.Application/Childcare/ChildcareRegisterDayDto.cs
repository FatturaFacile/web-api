// <copyright file="ChildcareRegisterDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A day of the monthly register.</summary>
/// <param name="Status">present or absent.</param>
/// <param name="AbsenceReason">The reason of an absence.</param>
/// <param name="CheckInAt">Arrival, HH:mm (UTC).</param>
/// <param name="CheckOutAt">Departure, HH:mm (UTC).</param>
public sealed record ChildcareRegisterDayDto(string Status, string? AbsenceReason, string? CheckInAt, string? CheckOutAt);
