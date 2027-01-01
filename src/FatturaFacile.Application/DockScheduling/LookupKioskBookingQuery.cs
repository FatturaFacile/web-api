// <copyright file="LookupKioskBookingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to lookup kiosk booking.</summary>
/// <param name="QrCode">The qr code.</param>
/// <param name="Reference">The reference.</param>
/// <param name="Plate">The plate.</param>
public sealed record LookupKioskBookingQuery(string? QrCode, string? Reference, string? Plate) : IQuery<DockKioskAppointmentDto>;
