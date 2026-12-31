// <copyright file="DockCertificateAppointmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The booking of a certificate.</summary>
/// <param name="BookingReference">The booking reference.</param>
/// <param name="ReferenceType">The reference type.</param>
/// <param name="ReferenceNumber">The reference number.</param>
/// <param name="PalletCount">The pallet count.</param>
public sealed record DockCertificateAppointmentDto(
    string BookingReference, string ReferenceType, string? ReferenceNumber, int PalletCount);
