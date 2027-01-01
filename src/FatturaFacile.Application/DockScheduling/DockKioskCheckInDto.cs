// <copyright file="DockKioskCheckInDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The result of a kiosk check-in.</summary>
/// <param name="BookingReference">The booking reference.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="WaitingBay">The waiting bay.</param>
/// <param name="GateCheckInAt">The gate check in at.</param>
/// <param name="Status">The status.</param>
/// <param name="Message">The message.</param>
public sealed record DockKioskCheckInDto(
    string BookingReference, string? TractorPlate, string? WaitingBay, DateTime? GateCheckInAt, string Status, string Message);
